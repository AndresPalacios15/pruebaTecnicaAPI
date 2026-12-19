using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using PruebaTecnicaAPI.Tests.Soporte;
using Reqnroll;
using Xunit;

namespace PruebaTecnicaAPI.Tests.Pasos;

[Binding]
public class PasosHttp(ContextoEscenario contexto)
{
    public static List<string> Nombres(string lista) =>
        Regex.Matches(lista, "\"([^\"]+)\"").Select(coincidencia => coincidencia.Groups[1].Value).ToList();

    [When(@"^hago un (GET|POST|PUT|DELETE) a (/api/v1/[\w/]+)$")]
    public Task HagoUnaPeticion(string metodo, string ruta) =>
        contexto.EnviarAsync(new HttpMethod(metodo), ruta, metodo is "POST" or "PUT" ? contexto.Cuerpo : null);

    [When(@"^hago un (GET|PUT|DELETE) a /api/v1/(classes|weapons)/\{id\} de ""([^""]+)""$")]
    public async Task HagoUnaPeticionAlRegistro(string metodo, string recurso, string nombre)
    {
        var id = recurso == "classes"
            ? await BaseDeDatos.IdDeClaseExistenteAsync(nombre)
            : (await BaseDeDatos.ArmaExistenteAsync(nombre)).Id;

        contexto.IdSolicitado = id;
        await contexto.EnviarAsync(new HttpMethod(metodo), $"/api/v1/{recurso}/{id}", metodo == "PUT" ? contexto.Cuerpo : null);
    }

    [Then(@"^debería recibir status (\d+)$")]
    public void DeberiaRecibirStatus(int status)
    {
        Assert.True(status == contexto.Status, $"Se esperaba status {status} y llegó {contexto.Status}: {contexto.Texto}");

        if (status < 400)
            return;

        var errores = contexto.Json?["errors"] as JsonArray;
        Assert.True(errores is { Count: > 0 }, $"El error no trae el formato {{\"errors\":[...]}}: {contexto.Texto}");
        Assert.All(errores, error =>
        {
            var objeto = Assert.IsType<JsonObject>(error);
            Assert.True(objeto.ContainsKey("field"), $"Un error no trae \"field\": {contexto.Texto}");
            Assert.False(string.IsNullOrWhiteSpace((string?)objeto["message"]), $"Un error no trae \"message\": {contexto.Texto}");
        });
    }

    [Then(@"^debería recibir el error ""([^""]+)"" en el campo ""([^""]+)""$")]
    public void DeberiaRecibirElErrorEnElCampo(string mensaje, string campo) =>
        Assert.Contains(new ErrorRecibido(campo, mensaje), contexto.Errores());

    [Then(@"^debería recibir el error ""([^""]+)""$")]
    public void DeberiaRecibirElError(string mensaje) =>
        Assert.Contains(new ErrorRecibido(null, mensaje), contexto.Errores());

    [Then(@"^debería recibir un error en el campo ""([^""]+)""$")]
    public void DeberiaRecibirUnErrorEnElCampo(string campo) =>
        Assert.Contains(contexto.Errores(), error => error.Campo == campo);
}
