using System.ComponentModel;
using System.Text.Json.Serialization;

namespace PruebaTecnicaAPI.Models;

[Description("Datos para crear o editar un arma")]
public class ArmaRequest
{
    [JsonPropertyName("name")]
    [Description("Requerido, máximo 50 caracteres y único entre las armas activas")]
    public string? Nombre { get; init; }

    [JsonPropertyName("description")]
    [Description("Opcional, máximo 200 caracteres")]
    public string? Descripcion { get; init; }

    [JsonPropertyName("price")]
    [Description("Requerido. Monedas de oro con máximo 2 decimales, dentro del rango de la rareza")]
    public decimal? Precio { get; init; }

    [JsonPropertyName("rarityId")]
    [Description("Requerido. Id de una rareza del catálogo (GET /api/v1/rarities)")]
    public int? RarezaId { get; init; }

    [JsonPropertyName("classes")]
    [Description("Ids de las clases que pueden usar el arma. Al menos una y no más que el máximo de la rareza")]
    public List<int>? Clases { get; init; }
}
