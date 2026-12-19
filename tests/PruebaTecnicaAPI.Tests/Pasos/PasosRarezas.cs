using PruebaTecnicaAPI.Tests.Soporte;
using Reqnroll;
using Xunit;

namespace PruebaTecnicaAPI.Tests.Pasos;

[Binding]
public class PasosRarezas(ContextoEscenario contexto)
{
    [Then(@"^debería ver las rarezas (.+) con su precio mínimo, precio máximo y máximo de clases$")]
    public async Task DeberiaVerLasRarezas(string lista)
    {
        var esperadas = PasosHttp.Nombres(lista);
        var recibidas = contexto.Elementos();
        Assert.Equal(esperadas.Order(), recibidas.Select(rareza => (string)rareza!["name"]!).Order());

        foreach (var catalogo in (await BaseDeDatos.RarezasAsync()).Where(rareza => esperadas.Contains(rareza.Nombre)))
        {
            var rareza = recibidas.Single(r => (string)r!["name"]! == catalogo.Nombre)!.AsObject();
            Assert.Equal(catalogo.Id, (int)rareza["id"]!);
            Assert.Equal(catalogo.PrecioMinimo, (decimal)rareza["minPrice"]!);
            Assert.Equal(catalogo.PrecioMaximo, (decimal)rareza["maxPrice"]!);
            Assert.True(rareza.ContainsKey("maxClasses"), $"La rareza {catalogo.Nombre} no trae maxClasses");
            Assert.Equal(catalogo.MaxClases, (int?)rareza["maxClasses"]);
        }
    }

    [Then(@"^la rareza ""([^""]+)"" debería tener máximo (\d+) clases?$")]
    public void LaRarezaDeberiaTenerMaximo(string nombre, int maximo)
    {
        var rareza = contexto.Elementos().Single(r => (string)r!["name"]! == nombre)!;
        Assert.Equal(maximo, (int?)rareza["maxClasses"]);
    }
}
