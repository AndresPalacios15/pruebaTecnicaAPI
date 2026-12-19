using System.ComponentModel;
using System.Text.Json.Serialization;

namespace PruebaTecnicaAPI.Models;

[Description("Arma activa con su rareza y sus clases")]
public class Arma
{
    [JsonPropertyName("id")]
    public int Id { get; init; }

    [JsonPropertyName("name")]
    public string Nombre { get; init; } = "";

    [JsonPropertyName("description")]
    public string? Descripcion { get; init; }

    [JsonPropertyName("price")]
    [Description("Precio en monedas de oro")]
    public decimal Precio { get; init; }

    [JsonPropertyName("rarity")]
    public Referencia Rareza { get; init; } = new();

    [JsonPropertyName("classes")]
    [Description("Clases que pueden usar el arma")]
    public List<Referencia> Clases { get; init; } = [];
}
