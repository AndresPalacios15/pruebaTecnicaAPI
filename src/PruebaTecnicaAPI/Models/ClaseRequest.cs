using System.Text.Json.Serialization;

namespace PruebaTecnicaAPI.Models;

public class ClaseRequest
{
    [JsonPropertyName("name")]
    public string? Nombre { get; init; }

    [JsonPropertyName("description")]
    public string? Descripcion { get; init; }
}
