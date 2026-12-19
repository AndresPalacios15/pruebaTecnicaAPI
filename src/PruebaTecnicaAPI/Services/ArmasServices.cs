using System.Data;
using System.Globalization;
using Microsoft.Data.SqlClient;
using PruebaTecnicaAPI.Database;
using PruebaTecnicaAPI.Models;

namespace PruebaTecnicaAPI.Services;

public class ArmasServices(ConexionBD conexionBD)
{
    private const int TamanoMaximoPagina = 100;
    private const string MensajeNoExiste = "El arma no existe";

    private const string SelectArma = """
        SELECT a.Id, a.Nombre, a.Descripcion, a.Precio, r.Id, r.Nombre
        FROM dbo.Arma a
        JOIN dbo.Rareza r ON r.Id = a.RarezaId
        """;

    private const string FiltrosListado = """
        WHERE a.Activa = 1
          AND (@nombre IS NULL OR a.Nombre LIKE N'%' + @nombre + N'%' ESCAPE N'\')
          AND (@rarezaId IS NULL OR a.RarezaId = @rarezaId)
          AND (@claseId IS NULL OR EXISTS (
                SELECT 1 FROM dbo.ArmaClase ac WHERE ac.ArmaId = a.Id AND ac.ClaseId = @claseId))
        """;

    private sealed record DatosArma(string Nombre, string? Descripcion, decimal Precio, int RarezaId, List<int> ClaseIds);

    public async Task<ListadoPaginado<Arma>> ObtenerArmasAsync(string? nombre, int? claseId, int? rarezaId, int pagina, int tamanoPagina)
    {
        var errores = new List<ErrorDetalle>();
        if (pagina < 1)
            errores.Add(new("page", "La página debe ser 1 o mayor"));
        if (tamanoPagina is < 1 or > TamanoMaximoPagina)
            errores.Add(new("pageSize", $"El tamaño de página debe estar entre 1 y {TamanoMaximoPagina}"));
        if (errores.Count > 0)
            throw new ValidacionException(errores);

        await using var conexion = await conexionBD.ObtenerConexionAsync();
        await using var comando = conexion.CrearComando($"""
            SELECT COUNT(*)
            FROM dbo.Arma a
            {FiltrosListado};

            {SelectArma}
            {FiltrosListado}
            ORDER BY a.Id
            OFFSET @salto ROWS FETCH NEXT @tamano ROWS ONLY;
            """);

        var filtroNombre = string.IsNullOrWhiteSpace(nombre) ? null : EscaparLike(nombre.Trim());
        comando.Parameters.Add("@nombre", SqlDbType.NVarChar, -1).Value = (object?)filtroNombre ?? DBNull.Value;
        comando.Parameters.Add("@rarezaId", SqlDbType.Int).Value = (object?)rarezaId ?? DBNull.Value;
        comando.Parameters.Add("@claseId", SqlDbType.Int).Value = (object?)claseId ?? DBNull.Value;
        comando.Parameters.Add("@salto", SqlDbType.BigInt).Value = (long)(pagina - 1) * tamanoPagina;
        comando.Parameters.Add("@tamano", SqlDbType.Int).Value = tamanoPagina;

        int total;
        var armas = new List<Arma>();
        await using (var lector = await comando.ExecuteReaderAsync())
        {
            await lector.ReadAsync();
            total = lector.GetInt32(0);

            await lector.NextResultAsync();
            while (await lector.ReadAsync())
                armas.Add(LeerArma(lector));
        }

        await CargarClasesAsync(conexion, null, armas);

        return new ListadoPaginado<Arma>
        {
            Elementos = armas,
            Pagina = pagina,
            TamanoPagina = tamanoPagina,
            Total = total,
        };
    }

    public async Task<Arma> ObtenerArmaAsync(int id)
    {
        await using var conexion = await conexionBD.ObtenerConexionAsync();
        return await BuscarArmaAsync(conexion, null, id) ?? throw new NoEncontradoException(MensajeNoExiste);
    }

    public async Task<Arma> CrearArmaAsync(ArmaRequest datos)
    {
        await using var conexion = await conexionBD.ObtenerConexionAsync();
        await using var transaccion = (SqlTransaction)await conexion.BeginTransactionAsync();

        var arma = await ValidarAsync(conexion, transaccion, datos, null);

        int id;
        await using (var comando = conexion.CrearComando("""
            INSERT INTO dbo.Arma (Nombre, Descripcion, RarezaId, Precio)
            OUTPUT INSERTED.Id
            VALUES (@nombre, @descripcion, @rarezaId, @precio);
            """, transaccion))
        {
            AgregarParametros(comando, arma);
            id = (int)(await EjecutarAsync(comando.ExecuteScalarAsync))!;
        }

        await GuardarClasesAsync(conexion, transaccion, id, arma.ClaseIds);
        await transaccion.CommitAsync();

        return (await BuscarArmaAsync(conexion, null, id))!;
    }

    public async Task<Arma> EditarArmaAsync(int id, ArmaRequest datos)
    {
        await using var conexion = await conexionBD.ObtenerConexionAsync();
        await using var transaccion = (SqlTransaction)await conexion.BeginTransactionAsync();

        if (!await ExisteArmaAsync(conexion, transaccion, id))
            throw new NoEncontradoException(MensajeNoExiste);

        var arma = await ValidarAsync(conexion, transaccion, datos, id);

        await using (var comando = conexion.CrearComando("""
            UPDATE dbo.Arma
            SET Nombre = @nombre, Descripcion = @descripcion, RarezaId = @rarezaId, Precio = @precio
            WHERE Id = @id;

            DELETE FROM dbo.ArmaClase WHERE ArmaId = @id;
            """, transaccion))
        {
            AgregarParametros(comando, arma);
            comando.Parameters.Add("@id", SqlDbType.Int).Value = id;
            await EjecutarAsync(comando.ExecuteNonQueryAsync);
        }

        await GuardarClasesAsync(conexion, transaccion, id, arma.ClaseIds);
        await transaccion.CommitAsync();

        return (await BuscarArmaAsync(conexion, null, id))!;
    }

    public async Task EliminarArmaAsync(int id)
    {
        await using var conexion = await conexionBD.ObtenerConexionAsync();
        await using var comando = conexion.CrearComando("UPDATE dbo.Arma SET Activa = 0 WHERE Id = @id AND Activa = 1;");
        comando.Parameters.Add("@id", SqlDbType.Int).Value = id;

        if (await comando.ExecuteNonQueryAsync() == 0)
            throw new NoEncontradoException(MensajeNoExiste);
    }

    private static async Task<DatosArma> ValidarAsync(SqlConnection conexion, SqlTransaction transaccion, ArmaRequest datos, int? idActual)
    {
        var errores = new List<ErrorDetalle>();
        var nombre = ValidacionesComunes.NormalizarNombre(datos.Nombre);
        var descripcion = ValidacionesComunes.NormalizarDescripcion(datos.Descripcion);
        var claseIds = datos.Clases?.Distinct().ToList() ?? [];

        await ValidacionesComunes.ValidarNombreAsync(errores, nombre, () => NombreEnUsoAsync(conexion, transaccion, nombre, idActual));
        ValidacionesComunes.ValidarDescripcion(errores, descripcion);

        decimal? precio = null;
        if (datos.Precio is null)
            errores.Add(new("price", "El precio es requerido"));
        else if (datos.Precio.Value != decimal.Round(datos.Precio.Value, 2))
            errores.Add(new("price", "El precio debe tener máximo 2 decimales"));
        else
            precio = datos.Precio.Value;

        Rareza? rareza = null;
        if (datos.RarezaId is null)
            errores.Add(new("rarityId", "La rareza es requerida"));
        else if ((rareza = await RarezasServices.BuscarRarezaAsync(conexion, transaccion, datos.RarezaId.Value)) is null)
            errores.Add(new("rarityId", "La rareza no existe"));

        if (claseIds.Count == 0)
            errores.Add(new("classes", "El arma debe tener al menos una clase"));
        else if (await BuscarClasesInexistentesAsync(conexion, transaccion, claseIds) is { Count: > 0 } inexistentes)
            errores.Add(new("classes", inexistentes.Count == 1
                ? $"La clase {inexistentes[0]} no existe"
                : $"Las clases {string.Join(", ", inexistentes)} no existen"));

        if (rareza is not null)
        {
            if (precio is not null && (precio < rareza.PrecioMinimo || precio > rareza.PrecioMaximo))
                errores.Add(new("price",
                    $"El precio debe estar entre {Formatear(rareza.PrecioMinimo)} y {Formatear(rareza.PrecioMaximo)} para la rareza {rareza.Nombre}"));

            if (rareza.MaxClases is int maximo && claseIds.Count > maximo)
                errores.Add(new("classes", $"La rareza {rareza.Nombre} permite máximo {maximo} {(maximo == 1 ? "clase" : "clases")}"));
        }

        if (errores.Count > 0)
            throw new ValidacionException(errores);

        return new DatosArma(nombre, descripcion, precio!.Value, rareza!.Id, claseIds);
    }

    private static async Task<bool> NombreEnUsoAsync(SqlConnection conexion, SqlTransaction transaccion, string nombre, int? idActual)
    {
        await using var comando = conexion.CrearComando("""
            SELECT COUNT(*) FROM dbo.Arma
            WHERE Nombre = @nombre AND Activa = 1 AND (@idActual IS NULL OR Id <> @idActual);
            """, transaccion);
        comando.Parameters.Add("@nombre", SqlDbType.NVarChar, ValidacionesComunes.LargoMaximoNombre).Value = nombre;
        comando.Parameters.Add("@idActual", SqlDbType.Int).Value = (object?)idActual ?? DBNull.Value;

        return (int)(await comando.ExecuteScalarAsync())! > 0;
    }

    private static async Task<List<int>> BuscarClasesInexistentesAsync(SqlConnection conexion, SqlTransaction transaccion, List<int> claseIds)
    {
        await using var comando = conexion.CrearComando("""
            SELECT ids.Id
            FROM OPENJSON(@claseIds) WITH (Id INT '$') AS ids
            WHERE NOT EXISTS (SELECT 1 FROM dbo.Clase c WHERE c.Id = ids.Id)
            ORDER BY ids.Id;
            """, transaccion);
        comando.AgregarListaDeIds("@claseIds", claseIds);

        var inexistentes = new List<int>();
        await using var lector = await comando.ExecuteReaderAsync();
        while (await lector.ReadAsync())
            inexistentes.Add(lector.GetInt32(0));

        return inexistentes;
    }

    private static async Task<bool> ExisteArmaAsync(SqlConnection conexion, SqlTransaction transaccion, int id)
    {
        await using var comando = conexion.CrearComando(
            "SELECT COUNT(*) FROM dbo.Arma WITH (UPDLOCK, HOLDLOCK) WHERE Id = @id AND Activa = 1;", transaccion);
        comando.Parameters.Add("@id", SqlDbType.Int).Value = id;

        return (int)(await comando.ExecuteScalarAsync())! > 0;
    }

    private static async Task GuardarClasesAsync(SqlConnection conexion, SqlTransaction transaccion, int armaId, List<int> claseIds)
    {
        await using var comando = conexion.CrearComando("""
            INSERT INTO dbo.ArmaClase (ArmaId, ClaseId)
            SELECT @armaId, ids.Id
            FROM OPENJSON(@claseIds) WITH (Id INT '$') AS ids;
            """, transaccion);
        comando.Parameters.Add("@armaId", SqlDbType.Int).Value = armaId;
        comando.AgregarListaDeIds("@claseIds", claseIds);

        try
        {
            await comando.ExecuteNonQueryAsync();
        }
        catch (SqlException error) when (error.EsReferenciaEnUso())
        {
            throw new ValidacionException("classes", "Una de las clases ya no existe");
        }
    }

    private static async Task<Arma?> BuscarArmaAsync(SqlConnection conexion, SqlTransaction? transaccion, int id)
    {
        Arma? arma;
        await using (var comando = conexion.CrearComando($"{SelectArma} WHERE a.Id = @id AND a.Activa = 1;", transaccion))
        {
            comando.Parameters.Add("@id", SqlDbType.Int).Value = id;
            await using var lector = await comando.ExecuteReaderAsync();
            arma = await lector.ReadAsync() ? LeerArma(lector) : null;
        }

        if (arma is not null)
            await CargarClasesAsync(conexion, transaccion, [arma]);

        return arma;
    }

    private static async Task CargarClasesAsync(SqlConnection conexion, SqlTransaction? transaccion, List<Arma> armas)
    {
        if (armas.Count == 0)
            return;

        await using var comando = conexion.CrearComando("""
            SELECT ac.ArmaId, c.Id, c.Nombre
            FROM dbo.ArmaClase ac
            JOIN dbo.Clase c ON c.Id = ac.ClaseId
            WHERE ac.ArmaId IN (SELECT ids.Id FROM OPENJSON(@armaIds) WITH (Id INT '$') AS ids)
            ORDER BY ac.ArmaId, c.Id;
            """, transaccion);
        comando.AgregarListaDeIds("@armaIds", armas.Select(a => a.Id));

        var armasPorId = armas.ToDictionary(a => a.Id);
        await using var lector = await comando.ExecuteReaderAsync();
        while (await lector.ReadAsync())
            armasPorId[lector.GetInt32(0)].Clases.Add(new Referencia { Id = lector.GetInt32(1), Nombre = lector.GetString(2) });
    }

    private static async Task<T> EjecutarAsync<T>(Func<Task<T>> ejecutar)
    {
        try
        {
            return await ejecutar();
        }
        catch (SqlException error) when (error.EsRegistroDuplicado())
        {
            throw ValidacionesComunes.NombreEnUso();
        }
    }

    private static void AgregarParametros(SqlCommand comando, DatosArma arma)
    {
        comando.Parameters.Add("@nombre", SqlDbType.NVarChar, ValidacionesComunes.LargoMaximoNombre).Value = arma.Nombre;
        comando.Parameters.Add("@descripcion", SqlDbType.NVarChar, ValidacionesComunes.LargoMaximoDescripcion).Value =
            (object?)arma.Descripcion ?? DBNull.Value;
        comando.Parameters.Add("@rarezaId", SqlDbType.Int).Value = arma.RarezaId;

        var precio = comando.Parameters.Add("@precio", SqlDbType.Decimal);
        precio.Precision = 10;
        precio.Scale = 2;
        precio.Value = arma.Precio;
    }

    private static Arma LeerArma(SqlDataReader lector) => new()
    {
        Id = lector.GetInt32(0),
        Nombre = lector.GetString(1),
        Descripcion = lector.IsDBNull(2) ? null : lector.GetString(2),
        Precio = lector.GetDecimal(3),
        Rareza = new Referencia { Id = lector.GetInt32(4), Nombre = lector.GetString(5) },
    };

    private static string Formatear(decimal valor) => valor.ToString("0.00", CultureInfo.InvariantCulture);

    private static string EscaparLike(string texto) =>
        texto.Replace(@"\", @"\\").Replace("%", @"\%").Replace("_", @"\_").Replace("[", @"\[");
}
