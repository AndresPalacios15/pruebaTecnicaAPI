using System.Text.Json.Serialization;

namespace PruebaTecnicaAPI.Models;

public class ArmaRequest
{
    [JsonPropertyName("name")]
    public string? Nombre { get; init; }

    [JsonPropertyName("description")]
    public string? Descripcion { get; init; }

    [JsonPropertyName("price")]
    public decimal? Precio { get; init; }

    [JsonPropertyName("rarityId")]
    public int? RarezaId { get; init; }

    [JsonPropertyName("classes")]
    public List<int>? Clases { get; init; }
}
