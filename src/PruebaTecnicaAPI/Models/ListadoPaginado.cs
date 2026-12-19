using System.ComponentModel;
using System.Text.Json.Serialization;

namespace PruebaTecnicaAPI.Models;

public class ListadoPaginado<T>
{
    [JsonPropertyName("items")]
    [Description("Elementos de la página")]
    public List<T> Elementos { get; init; } = [];

    [JsonPropertyName("page")]
    public int Pagina { get; init; }

    [JsonPropertyName("pageSize")]
    public int TamanoPagina { get; init; }

    [JsonPropertyName("totalCount")]
    [Description("Total de registros que cumplen los filtros, en todas las páginas")]
    public int Total { get; init; }
}
