using System.Text.Json.Serialization;

namespace PruebaTecnicaAPI.Models;

public class Rareza
{
    [JsonPropertyName("id")]
    public int Id { get; init; }

    [JsonPropertyName("name")]
    public string Nombre { get; init; } = "";

    [JsonPropertyName("minPrice")]
    public decimal PrecioMinimo { get; init; }

    [JsonPropertyName("maxPrice")]
    public decimal PrecioMaximo { get; init; }

    [JsonPropertyName("maxClasses")]
    public int? MaxClases { get; init; }
}
