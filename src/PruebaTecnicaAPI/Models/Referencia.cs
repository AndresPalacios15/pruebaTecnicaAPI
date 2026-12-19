using System.Text.Json.Serialization;

namespace PruebaTecnicaAPI.Models;

public class Referencia
{
    [JsonPropertyName("id")]
    public int Id { get; init; }

    [JsonPropertyName("name")]
    public string Nombre { get; init; } = "";
}
