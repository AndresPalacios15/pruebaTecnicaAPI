using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Reqnroll;

[assembly: Xunit.CollectionBehavior(DisableTestParallelization = true)]

namespace PruebaTecnicaAPI.Tests.Soporte;

[Binding]
public class Ganchos
{
    public static ApiDePruebas Api { get; private set; } = null!;

    [BeforeTestRun]
    public static async Task PrepararAsync()
    {
        Api = new ApiDePruebas();
        BaseDeDatos.Conexion = Api.Services.GetRequiredService<IConfiguration>().GetConnectionString("Armeria")!;

        try
        {
            await BaseDeDatos.CrearAsync();
        }
        catch (SqlException error)
        {
            throw new InvalidOperationException(
                "No se pudo crear la base de pruebas. Revisa que SQL Server esté corriendo (docker compose up -d).", error);
        }
    }

    [BeforeScenario]
    public static Task LimpiarAsync() => BaseDeDatos.LimpiarAsync();

    [AfterTestRun]
    public static async Task TerminarAsync()
    {
        await Api.DisposeAsync();
        await BaseDeDatos.EliminarAsync();
    }
}
