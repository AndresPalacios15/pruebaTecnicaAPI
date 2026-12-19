using System.Data;
using Microsoft.Data.SqlClient;
using PruebaTecnicaAPI.Database;
using PruebaTecnicaAPI.Models;

namespace PruebaTecnicaAPI.Services;

public class ClasesServices(ConexionBD conexionBD)
{
    private const string SelectClase = "SELECT Id, Nombre, Descripcion FROM dbo.Clase";
    private const string MensajeNoExiste = "La clase no existe";
    private const string MensajeTieneArmas = "No se puede eliminar la clase porque tiene armas asignadas";

    private sealed record DatosClase(string Nombre, string? Descripcion);

    public async Task<List<Clase>> ObtenerClasesAsync()
    {
        await using var conexion = await conexionBD.ObtenerConexionAsync();
        await using var comando = conexion.CrearComando($"{SelectClase} ORDER BY Id;");

        var clases = new List<Clase>();
        await using var lector = await comando.ExecuteReaderAsync();
        while (await lector.ReadAsync())
            clases.Add(LeerClase(lector));

        return clases;
    }

    public async Task<Clase> ObtenerClaseAsync(int id)
    {
        await using var conexion = await conexionBD.ObtenerConexionAsync();
        return await BuscarClaseAsync(conexion, id) ?? throw new NoEncontradoException(MensajeNoExiste);
    }

    public async Task<Clase> CrearClaseAsync(ClaseRequest datos)
    {
        await using var conexion = await conexionBD.ObtenerConexionAsync();
        var clase = await ValidarAsync(conexion, datos, null);

        await using var comando = conexion.CrearComando("""
            INSERT INTO dbo.Clase (Nombre, Descripcion)
            OUTPUT INSERTED.Id, INSERTED.Nombre, INSERTED.Descripcion
            VALUES (@nombre, @descripcion);
            """);
        AgregarParametros(comando, clase);

        return (await GuardarYLeerAsync(comando))!;
    }

    public async Task<Clase> EditarClaseAsync(int id, ClaseRequest datos)
    {
        await using var conexion = await conexionBD.ObtenerConexionAsync();
        if (await BuscarClaseAsync(conexion, id) is null)
            throw new NoEncontradoException(MensajeNoExiste);

        var clase = await ValidarAsync(conexion, datos, id);

        await using var comando = conexion.CrearComando("""
            UPDATE dbo.Clase
            SET Nombre = @nombre, Descripcion = @descripcion
            OUTPUT INSERTED.Id, INSERTED.Nombre, INSERTED.Descripcion
            WHERE Id = @id;
            """);
        AgregarParametros(comando, clase);
        comando.Parameters.Add("@id", SqlDbType.Int).Value = id;

        return await GuardarYLeerAsync(comando) ?? throw new NoEncontradoException(MensajeNoExiste);
    }

    public async Task EliminarClaseAsync(int id)
    {
        await using var conexion = await conexionBD.ObtenerConexionAsync();
        await using var transaccion = (SqlTransaction)await conexion.BeginTransactionAsync();

        await using (var consulta = conexion.CrearComando("""
            SELECT
                (SELECT COUNT(*) FROM dbo.Clase WITH (UPDLOCK, HOLDLOCK) WHERE Id = @id),
                (SELECT COUNT(*)
                 FROM dbo.ArmaClase ac
                 JOIN dbo.Arma a ON a.Id = ac.ArmaId
                 WHERE ac.ClaseId = @id AND a.Activa = 1);
            """, transaccion))
        {
            consulta.Parameters.Add("@id", SqlDbType.Int).Value = id;
            await using var lector = await consulta.ExecuteReaderAsync();
            await lector.ReadAsync();

            if (lector.GetInt32(0) == 0)
                throw new NoEncontradoException(MensajeNoExiste);
            if (lector.GetInt32(1) > 0)
                throw new ValidacionException(null, MensajeTieneArmas);
        }

        await using var comando = conexion.CrearComando("""
            DELETE ac
            FROM dbo.ArmaClase ac
            JOIN dbo.Arma a ON a.Id = ac.ArmaId
            WHERE ac.ClaseId = @id AND a.Activa = 0;

            DELETE FROM dbo.Clase WHERE Id = @id;
            """, transaccion);
        comando.Parameters.Add("@id", SqlDbType.Int).Value = id;

        try
        {
            await comando.ExecuteNonQueryAsync();
        }
        catch (SqlException error) when (error.EsReferenciaEnUso())
        {
            throw new ValidacionException(null, MensajeTieneArmas);
        }

        await transaccion.CommitAsync();
    }

    private static async Task<DatosClase> ValidarAsync(SqlConnection conexion, ClaseRequest datos, int? idActual)
    {
        var errores = new List<ErrorDetalle>();
        var nombre = ValidacionesComunes.NormalizarNombre(datos.Nombre);
        var descripcion = ValidacionesComunes.NormalizarDescripcion(datos.Descripcion);

        await ValidacionesComunes.ValidarNombreAsync(errores, nombre, () => NombreEnUsoAsync(conexion, nombre, idActual));
        ValidacionesComunes.ValidarDescripcion(errores, descripcion);

        if (errores.Count > 0)
            throw new ValidacionException(errores);

        return new DatosClase(nombre, descripcion);
    }

    private static async Task<bool> NombreEnUsoAsync(SqlConnection conexion, string nombre, int? idActual)
    {
        await using var comando = conexion.CrearComando("""
            SELECT COUNT(*) FROM dbo.Clase
            WHERE Nombre = @nombre AND (@idActual IS NULL OR Id <> @idActual);
            """);
        comando.Parameters.Add("@nombre", SqlDbType.NVarChar, ValidacionesComunes.LargoMaximoNombre).Value = nombre;
        comando.Parameters.Add("@idActual", SqlDbType.Int).Value = (object?)idActual ?? DBNull.Value;

        return (int)(await comando.ExecuteScalarAsync())! > 0;
    }

    private static async Task<Clase?> BuscarClaseAsync(SqlConnection conexion, int id)
    {
        await using var comando = conexion.CrearComando($"{SelectClase} WHERE Id = @id;");
        comando.Parameters.Add("@id", SqlDbType.Int).Value = id;

        await using var lector = await comando.ExecuteReaderAsync();
        return await lector.ReadAsync() ? LeerClase(lector) : null;
    }

    private static async Task<Clase?> GuardarYLeerAsync(SqlCommand comando)
    {
        try
        {
            await using var lector = await comando.ExecuteReaderAsync();
            return await lector.ReadAsync() ? LeerClase(lector) : null;
        }
        catch (SqlException error) when (error.EsRegistroDuplicado())
        {
            throw ValidacionesComunes.NombreEnUso();
        }
    }

    private static void AgregarParametros(SqlCommand comando, DatosClase clase)
    {
        comando.Parameters.Add("@nombre", SqlDbType.NVarChar, ValidacionesComunes.LargoMaximoNombre).Value = clase.Nombre;
        comando.Parameters.Add("@descripcion", SqlDbType.NVarChar, ValidacionesComunes.LargoMaximoDescripcion).Value =
            (object?)clase.Descripcion ?? DBNull.Value;
    }

    private static Clase LeerClase(SqlDataReader lector) => new()
    {
        Id = lector.GetInt32(0),
        Nombre = lector.GetString(1),
        Descripcion = lector.IsDBNull(2) ? null : lector.GetString(2),
    };
}
