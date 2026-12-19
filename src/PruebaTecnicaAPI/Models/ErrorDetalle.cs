using System.Text.Json.Serialization;

namespace PruebaTecnicaAPI.Models;

public class ErrorDetalle(string? campo, string mensaje)
{
    [JsonPropertyName("field")]
    public string? Campo { get; } = campo;

    [JsonPropertyName("message")]
    public string Mensaje { get; } = mensaje;
}
