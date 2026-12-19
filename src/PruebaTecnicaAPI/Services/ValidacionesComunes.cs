using PruebaTecnicaAPI.Models;
using PruebaTecnicaAPI.Resources;

namespace PruebaTecnicaAPI.Services;

internal static class ValidacionesComunes
{
    public const int LargoMaximoNombre = 50;
    public const int LargoMaximoDescripcion = 200;

    public static string NormalizarNombre(string? nombre) => nombre?.Trim() ?? "";

    public static string? NormalizarDescripcion(string? descripcion) =>
        string.IsNullOrWhiteSpace(descripcion) ? null : descripcion.Trim();

    public static async Task ValidarNombreAsync(List<ErrorDetalle> errores, string nombre, Func<Task<bool>> estaEnUso)
    {
        if (nombre.Length == 0)
            errores.Add(new("name", Mensajes.NombreRequerido));
        else if (nombre.Length > LargoMaximoNombre)
            errores.Add(new("name", string.Format(Mensajes.NombreMuyLargo, LargoMaximoNombre)));
        else if (await estaEnUso())
            errores.Add(new("name", Mensajes.NombreEnUso));
    }

    public static void ValidarDescripcion(List<ErrorDetalle> errores, string? descripcion)
    {
        if (descripcion?.Length > LargoMaximoDescripcion)
            errores.Add(new("description", string.Format(Mensajes.DescripcionMuyLarga, LargoMaximoDescripcion)));
    }

    public static ValidacionException NombreEnUso() => new("name", Mensajes.NombreEnUso);
}
