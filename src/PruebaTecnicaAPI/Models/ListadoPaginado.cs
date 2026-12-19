using System.Text.Json.Serialization;

namespace PruebaTecnicaAPI.Models;

public class ListadoPaginado<T>
{
    [JsonPropertyName("items")]
    public List<T> Elementos { get; init; } = [];

    [JsonPropertyName("page")]
    public int Pagina { get; init; }

    [JsonPropertyName("pageSize")]
    public int TamanoPagina { get; init; }

    [JsonPropertyName("totalCount")]
    public int Total { get; init; }
}
