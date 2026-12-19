using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace PruebaTecnicaAPI.Tests.Soporte;

public class ApiDePruebas : WebApplicationFactory<Program>
{
    public const string NombreBase = "ArmeriaPruebas";

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development");
        builder.ConfigureAppConfiguration((_, configuracion) =>
        {
            var original = configuracion.Build().GetConnectionString("Armeria")
                ?? throw new InvalidOperationException("Falta la cadena de conexión 'Armeria' en appsettings.Development.json");

            var conexion = new SqlConnectionStringBuilder(original) { InitialCatalog = NombreBase };
            configuracion.AddInMemoryCollection([new("ConnectionStrings:Armeria", conexion.ConnectionString)]);
        });
    }
}
