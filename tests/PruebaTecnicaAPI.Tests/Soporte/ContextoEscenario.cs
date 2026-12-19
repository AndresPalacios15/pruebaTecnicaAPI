using System.Net.Http.Json;
using System.Text.Json.Nodes;

namespace PruebaTecnicaAPI.Tests.Soporte;

public record ErrorRecibido(string? Campo, string Mensaje);

public class ContextoEscenario : IDisposable
{
    private readonly HttpClient cliente = Ganchos.Api.CreateClient();

    public object? Cuerpo { get; set; }
    public int Status { get; private set; }
    public string Texto { get; private set; } = "";
    public JsonNode? Json { get; private set; }
    public int? IdSolicitado { get; set; }
    public string? UltimaClase { get; set; }
    public string? UltimaArma { get; set; }
    public List<int> ClasesCreadas { get; } = [];

    public async Task EnviarAsync(HttpMethod metodo, string ruta, object? cuerpo = null)
    {
        using var peticion = new HttpRequestMessage(metodo, ruta);
        if (cuerpo is not null)
            peticion.Content = JsonContent.Create(cuerpo);

        using var respuesta = await cliente.SendAsync(peticion);
        Status = (int)respuesta.StatusCode;
        Texto = await respuesta.Content.ReadAsStringAsync();
        Json = string.IsNullOrWhiteSpace(Texto) ? null : JsonNode.Parse(Texto);
    }

    public JsonArray Elementos() =>
        Json switch
        {
            JsonArray lista => lista,
            JsonObject { } pagina when pagina["items"] is JsonArray elementos => elementos,
            _ => throw new InvalidOperationException($"La respuesta no trae un listado: {Texto}"),
        };

    public List<ErrorRecibido> Errores() =>
        (Json?["errors"] as JsonArray ?? throw new InvalidOperationException($"La respuesta no trae errores: {Texto}"))
        .Select(error => new ErrorRecibido((string?)error!["field"], (string)error["message"]!))
        .ToList();

    public void Dispose() => cliente.Dispose();
}
