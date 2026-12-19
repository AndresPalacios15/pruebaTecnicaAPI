using System.Text.Json.Serialization;

namespace PruebaTecnicaAPI.Models;

public class Arma
{
    [JsonPropertyName("id")]
    public int Id { get; init; }

    [JsonPropertyName("name")]
    public string Nombre { get; init; } = "";

    [JsonPropertyName("description")]
    public string? Descripcion { get; init; }

    [JsonPropertyName("price")]
    public decimal Precio { get; init; }

    [JsonPropertyName("rarity")]
    public Referencia Rareza { get; init; } = new();

    [JsonPropertyName("classes")]
    public List<Referencia> Clases { get; init; } = [];
}
