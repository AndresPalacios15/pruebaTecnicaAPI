using System.Text.Json.Serialization;

namespace PruebaTecnicaAPI.Models;

public class Clase
{
    [JsonPropertyName("id")]
    public int Id { get; init; }

    [JsonPropertyName("name")]
    public string Nombre { get; init; } = "";

    [JsonPropertyName("description")]
    public string? Descripcion { get; init; }
}
