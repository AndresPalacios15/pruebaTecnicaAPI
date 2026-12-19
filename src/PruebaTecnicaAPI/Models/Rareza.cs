using System.ComponentModel;
using System.Text.Json.Serialization;

namespace PruebaTecnicaAPI.Models;

[Description("Rareza del catálogo. Define el rango de precio y el máximo de clases de sus armas.")]
public class Rareza
{
    [JsonPropertyName("id")]
    public int Id { get; init; }

    [JsonPropertyName("name")]
    public string Nombre { get; init; } = "";

    [JsonPropertyName("minPrice")]
    [Description("Precio mínimo en monedas de oro")]
    public decimal PrecioMinimo { get; init; }

    [JsonPropertyName("maxPrice")]
    [Description("Precio máximo en monedas de oro")]
    public decimal PrecioMaximo { get; init; }

    [JsonPropertyName("maxClasses")]
    [Description("Máximo de clases que puede tener un arma de esta rareza; null = sin límite")]
    public int? MaxClases { get; init; }
}
