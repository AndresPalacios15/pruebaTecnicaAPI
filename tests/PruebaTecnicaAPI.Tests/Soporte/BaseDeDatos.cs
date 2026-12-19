using System.Text.RegularExpressions;
using Microsoft.Data.SqlClient;

namespace PruebaTecnicaAPI.Tests.Soporte;

public record RarezaBD(int Id, string Nombre, decimal PrecioMinimo, decimal PrecioMaximo, int? MaxClases);

public record ClaseBD(int Id, string Nombre, string? Descripcion);

public record ArmaBD(int Id, string Nombre, string? Descripcion, decimal Precio, int RarezaId, string Rareza, bool Activa, List<ClaseBD> Clases);

public static class BaseDeDatos
{
    public static string Conexion { get; set; } = "";

    private static string Nombre => new SqlConnectionStringBuilder(Conexion).InitialCatalog;

    private static string ConexionMaestra => new SqlConnectionStringBuilder(Conexion) { InitialCatalog = "master" }.ConnectionString;

    public static async Task CrearAsync()
    {
        await EliminarAsync();

        var script = await File.ReadAllTextAsync(Path.Combine(AppContext.BaseDirectory, "database", "01_crear_base.sql"));
        script = Regex.Replace(script, @"\bArmeria\b", Nombre);
        var lotes = Regex.Split(script, @"^\s*GO\s*$", RegexOptions.Multiline | RegexOptions.IgnoreCase)
            .Where(lote => !string.IsNullOrWhiteSpace(lote));

        await using var conexion = new SqlConnection(ConexionMaestra);
        await conexion.OpenAsync();
        foreach (var lote in lotes)
        {
            await using var comando = new SqlCommand(lote, conexion);
            await comando.ExecuteNonQueryAsync();
        }
    }

    public static async Task EliminarAsync()
    {
        SqlConnection.ClearAllPools();
        await using var conexion = new SqlConnection(ConexionMaestra);
        await conexion.OpenAsync();
        await using var comando = new SqlCommand(
            $"""
            IF DB_ID(N'{Nombre}') IS NOT NULL
            BEGIN
                ALTER DATABASE [{Nombre}] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
                DROP DATABASE [{Nombre}];
            END
            """, conexion);
        await comando.ExecuteNonQueryAsync();
    }

    public static Task LimpiarAsync() =>
        EjecutarAsync("DELETE FROM dbo.ArmaClase; DELETE FROM dbo.Arma; DELETE FROM dbo.Clase;");

    public static Task<int> CrearClaseAsync(string nombre) =>
        EscalarAsync<int>(
            "INSERT INTO dbo.Clase (Nombre, Descripcion) OUTPUT INSERTED.Id VALUES (@nombre, @descripcion)",
            ("@nombre", nombre), ("@descripcion", $"Descripción de {nombre}"));

    public static async Task<int> ObtenerOCrearClaseAsync(string nombre) =>
        await IdDeClaseAsync(nombre) ?? await CrearClaseAsync(nombre);

    public static Task<int?> IdDeClaseAsync(string nombre) =>
        EscalarAsync<int?>("SELECT Id FROM dbo.Clase WHERE Nombre = @nombre", ("@nombre", nombre));

    public static async Task<int> IdDeClaseExistenteAsync(string nombre) =>
        await IdDeClaseAsync(nombre) ?? throw new InvalidOperationException($"La clase \"{nombre}\" no existe en la base de datos");

    public static async Task<ClaseBD?> ClasePorIdAsync(int id) =>
        (await ListaAsync(
            "SELECT Id, Nombre, Descripcion FROM dbo.Clase WHERE Id = @id",
            lector => new ClaseBD(lector.GetInt32(0), lector.GetString(1), lector.IsDBNull(2) ? null : lector.GetString(2)),
            ("@id", id))).SingleOrDefault();

    public static Task<List<RarezaBD>> RarezasAsync() =>
        ListaAsync(
            "SELECT Id, Nombre, PrecioMinimo, PrecioMaximo, MaxClases FROM dbo.Rareza ORDER BY Id",
            lector => new RarezaBD(
                lector.GetInt32(0), lector.GetString(1), lector.GetDecimal(2), lector.GetDecimal(3),
                lector.IsDBNull(4) ? null : lector.GetInt32(4)));

    public static async Task<RarezaBD> RarezaAsync(string nombre)
    {
        var rarezas = await RarezasAsync();
        var femenino = nombre.EndsWith('o') ? nombre[..^1] + "a" : nombre;
        return rarezas.FirstOrDefault(r => r.Nombre == nombre)
            ?? rarezas.FirstOrDefault(r => r.Nombre == femenino)
            ?? throw new InvalidOperationException($"La rareza \"{nombre}\" no existe en el catálogo");
    }

    public static async Task<RarezaBD> RarezaQuePermiteAsync(int clases) =>
        (await RarezasAsync()).First(r => r.MaxClases is null || r.MaxClases >= clases);

    public static async Task<int> CrearArmaAsync(string nombre, RarezaBD rareza, IReadOnlyCollection<int> clases)
    {
        var id = await EscalarAsync<int>(
            """
            INSERT INTO dbo.Arma (Nombre, Descripcion, RarezaId, Precio)
            OUTPUT INSERTED.Id
            VALUES (@nombre, @descripcion, @rarezaId, @precio)
            """,
            ("@nombre", nombre), ("@descripcion", $"Descripción de {nombre}"),
            ("@rarezaId", rareza.Id), ("@precio", rareza.PrecioMinimo));

        foreach (var claseId in clases)
            await EjecutarAsync("INSERT INTO dbo.ArmaClase (ArmaId, ClaseId) VALUES (@armaId, @claseId)", ("@armaId", id), ("@claseId", claseId));

        return id;
    }

    public static async Task<ArmaBD?> ArmaAsync(string nombre)
    {
        var arma = (await ListaAsync(
            """
            SELECT TOP (1) a.Id, a.Nombre, a.Descripcion, a.Precio, a.RarezaId, r.Nombre, a.Activa
            FROM dbo.Arma a
            JOIN dbo.Rareza r ON r.Id = a.RarezaId
            WHERE a.Nombre = @nombre
            ORDER BY a.Id DESC
            """,
            lector => new ArmaBD(
                lector.GetInt32(0), lector.GetString(1), lector.IsDBNull(2) ? null : lector.GetString(2),
                lector.GetDecimal(3), lector.GetInt32(4), lector.GetString(5), lector.GetBoolean(6), []),
            ("@nombre", nombre))).SingleOrDefault();

        if (arma is null)
            return null;

        arma.Clases.AddRange(await ListaAsync(
            """
            SELECT c.Id, c.Nombre, c.Descripcion
            FROM dbo.ArmaClase ac
            JOIN dbo.Clase c ON c.Id = ac.ClaseId
            WHERE ac.ArmaId = @id
            """,
            lector => new ClaseBD(lector.GetInt32(0), lector.GetString(1), lector.IsDBNull(2) ? null : lector.GetString(2)),
            ("@id", arma.Id)));

        return arma;
    }

    public static async Task<ArmaBD> ArmaExistenteAsync(string nombre) =>
        await ArmaAsync(nombre) ?? throw new InvalidOperationException($"El arma \"{nombre}\" no existe en la base de datos");

    public static Task<int> ArmasActivasConNombreAsync(string nombre) =>
        EscalarAsync<int>("SELECT COUNT(*) FROM dbo.Arma WHERE Nombre = @nombre AND Activa = 1", ("@nombre", nombre));

    private static async Task EjecutarAsync(string sql, params (string Nombre, object Valor)[] parametros)
    {
        await using var conexion = await AbrirAsync();
        await using var comando = Comando(conexion, sql, parametros);
        await comando.ExecuteNonQueryAsync();
    }

    private static async Task<T> EscalarAsync<T>(string sql, params (string Nombre, object Valor)[] parametros)
    {
        await using var conexion = await AbrirAsync();
        await using var comando = Comando(conexion, sql, parametros);
        var valor = await comando.ExecuteScalarAsync();
        return valor is null or DBNull ? default! : (T)valor;
    }

    private static async Task<List<T>> ListaAsync<T>(string sql, Func<SqlDataReader, T> leer, params (string Nombre, object Valor)[] parametros)
    {
        await using var conexion = await AbrirAsync();
        await using var comando = Comando(conexion, sql, parametros);
        await using var lector = await comando.ExecuteReaderAsync();
        var filas = new List<T>();
        while (await lector.ReadAsync())
            filas.Add(leer(lector));
        return filas;
    }

    private static async Task<SqlConnection> AbrirAsync()
    {
        var conexion = new SqlConnection(Conexion);
        await conexion.OpenAsync();
        return conexion;
    }

    private static SqlCommand Comando(SqlConnection conexion, string sql, (string Nombre, object Valor)[] parametros)
    {
        var comando = new SqlCommand(sql, conexion);
        foreach (var (nombre, valor) in parametros)
            comando.Parameters.AddWithValue(nombre, valor);
        return comando;
    }
}
