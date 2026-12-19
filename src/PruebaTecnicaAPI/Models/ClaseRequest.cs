using System.ComponentModel;
using System.Text.Json.Serialization;

namespace PruebaTecnicaAPI.Models;

[Description("Datos para crear o editar una clase")]
public class ClaseRequest
{
    [JsonPropertyName("name")]
    [Description("Requerido, máximo 50 caracteres y único entre todas las clases")]
    public string? Nombre { get; init; }

    [JsonPropertyName("description")]
    [Description("Opcional, máximo 200 caracteres")]
    public string? Descripcion { get; init; }
}
