using System.ComponentModel;
using System.Text.Json.Serialization;

namespace PruebaTecnicaAPI.Models;

[Description("Formato de todos los errores de la API")]
public class RespuestaError(IReadOnlyList<ErrorDetalle> errores)
{
    [JsonPropertyName("errors")]
    public IReadOnlyList<ErrorDetalle> Errores { get; } = errores;
}
