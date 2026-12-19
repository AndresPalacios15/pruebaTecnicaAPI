using Microsoft.Data.SqlClient;

namespace PruebaTecnicaAPI.Database;

public class ConexionBD(IConfiguration configuracion)
{
    private readonly string cadenaConexion = configuracion.GetConnectionString("Armeria")
        ?? throw new InvalidOperationException("Falta la cadena de conexión 'Armeria' en appsettings.");

    public async Task<SqlConnection> ObtenerConexionAsync()
    {
        var conexion = new SqlConnection(cadenaConexion);
        await conexion.OpenAsync();
        return conexion;
    }
}
