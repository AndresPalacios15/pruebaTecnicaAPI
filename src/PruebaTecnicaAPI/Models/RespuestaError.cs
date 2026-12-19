using System.Text.Json.Serialization;

namespace PruebaTecnicaAPI.Models;

public class RespuestaError(IReadOnlyList<ErrorDetalle> errores)
{
    [JsonPropertyName("errors")]
    public IReadOnlyList<ErrorDetalle> Errores { get; } = errores;
}
