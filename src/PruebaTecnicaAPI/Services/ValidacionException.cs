using PruebaTecnicaAPI.Models;
using PruebaTecnicaAPI.Resources;

namespace PruebaTecnicaAPI.Services;

public class ValidacionException(IReadOnlyList<ErrorDetalle> errores) : Exception(Mensajes.ValidacionFallida)
{
    public ValidacionException(string? campo, string mensaje) : this([new ErrorDetalle(campo, mensaje)])
    {
    }

    public IReadOnlyList<ErrorDetalle> Errores { get; } = errores;
}
