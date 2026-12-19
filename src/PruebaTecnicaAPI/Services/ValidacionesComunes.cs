using PruebaTecnicaAPI.Models;

namespace PruebaTecnicaAPI.Services;

internal static class ValidacionesComunes
{
    public const int LargoMaximoNombre = 50;
    public const int LargoMaximoDescripcion = 200;
    private const string MensajeNombreEnUso = "El nombre ya está en uso";

    public static string NormalizarNombre(string? nombre) => nombre?.Trim() ?? "";

    public static string? NormalizarDescripcion(string? descripcion) =>
        string.IsNullOrWhiteSpace(descripcion) ? null : descripcion.Trim();

    public static async Task ValidarNombreAsync(List<ErrorDetalle> errores, string nombre, Func<Task<bool>> estaEnUso)
    {
        if (nombre.Length == 0)
            errores.Add(new("name", "El nombre es requerido"));
        else if (nombre.Length > LargoMaximoNombre)
            errores.Add(new("name", $"El nombre no puede tener más de {LargoMaximoNombre} caracteres"));
        else if (await estaEnUso())
            errores.Add(new("name", MensajeNombreEnUso));
    }

    public static void ValidarDescripcion(List<ErrorDetalle> errores, string? descripcion)
    {
        if (descripcion?.Length > LargoMaximoDescripcion)
            errores.Add(new("description", $"La descripción no puede tener más de {LargoMaximoDescripcion} caracteres"));
    }

    public static ValidacionException NombreEnUso() => new("name", MensajeNombreEnUso);
}
