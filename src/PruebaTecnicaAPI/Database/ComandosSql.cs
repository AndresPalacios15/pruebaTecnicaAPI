using System.Data;
using System.Text.Json;
using Microsoft.Data.SqlClient;

namespace PruebaTecnicaAPI.Database;

public static class ComandosSql
{
    public static SqlCommand CrearComando(this SqlConnection conexion, string sql, SqlTransaction? transaccion = null) =>
        new(sql, conexion, transaccion);

    public static void AgregarListaDeIds(this SqlCommand comando, string nombre, IEnumerable<int> ids) =>
        comando.Parameters.Add(nombre, SqlDbType.NVarChar, -1).Value = JsonSerializer.Serialize(ids);

    public static bool EsRegistroDuplicado(this SqlException error) => error.Number is 2601 or 2627;

    public static bool EsReferenciaEnUso(this SqlException error) => error.Number == 547;
}
