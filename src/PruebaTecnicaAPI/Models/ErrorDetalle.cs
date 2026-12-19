using System.ComponentModel;
using System.Text.Json.Serialization;

namespace PruebaTecnicaAPI.Models;

public class ErrorDetalle(string? campo, string mensaje)
{
    [JsonPropertyName("field")]
    [Description("Campo con el error, o null si el error no es de un campo en particular")]
    public string? Campo { get; } = campo;

    [JsonPropertyName("message")]
    public string Mensaje { get; } = mensaje;
}
