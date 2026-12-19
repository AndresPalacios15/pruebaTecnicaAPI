using PruebaTecnicaAPI.Models;

namespace PruebaTecnicaAPI.Services;

public class ValidacionException(IReadOnlyList<ErrorDetalle> errores) : Exception("La petición no cumple las validaciones")
{
    public ValidacionException(string? campo, string mensaje) : this([new ErrorDetalle(campo, mensaje)])
    {
    }

    public IReadOnlyList<ErrorDetalle> Errores { get; } = errores;
}
