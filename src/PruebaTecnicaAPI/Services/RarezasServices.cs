using System.Data;
using Microsoft.Data.SqlClient;
using PruebaTecnicaAPI.Database;
using PruebaTecnicaAPI.Models;

namespace PruebaTecnicaAPI.Services;

public class RarezasServices(ConexionBD conexionBD)
{
    private const string SelectRareza = "SELECT Id, Nombre, PrecioMinimo, PrecioMaximo, MaxClases FROM dbo.Rareza";

    public async Task<List<Rareza>> ObtenerRarezasAsync()
    {
        await using var conexion = await conexionBD.ObtenerConexionAsync();
        await using var comando = conexion.CrearComando($"{SelectRareza} ORDER BY Id;");

        var rarezas = new List<Rareza>();
        await using var lector = await comando.ExecuteReaderAsync();
        while (await lector.ReadAsync())
            rarezas.Add(LeerRareza(lector));

        return rarezas;
    }

    internal static async Task<Rareza?> BuscarRarezaAsync(SqlConnection conexion, SqlTransaction? transaccion, int id)
    {
        await using var comando = conexion.CrearComando($"{SelectRareza} WHERE Id = @id;", transaccion);
        comando.Parameters.Add("@id", SqlDbType.Int).Value = id;

        await using var lector = await comando.ExecuteReaderAsync();
        return await lector.ReadAsync() ? LeerRareza(lector) : null;
    }

    private static Rareza LeerRareza(SqlDataReader lector) => new()
    {
        Id = lector.GetInt32(0),
        Nombre = lector.GetString(1),
        PrecioMinimo = lector.GetDecimal(2),
        PrecioMaximo = lector.GetDecimal(3),
        MaxClases = lector.IsDBNull(4) ? null : lector.GetInt32(4),
    };
}
