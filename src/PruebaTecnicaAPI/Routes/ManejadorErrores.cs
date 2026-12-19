using Microsoft.AspNetCore.Diagnostics;
using PruebaTecnicaAPI.Models;
using PruebaTecnicaAPI.Services;

namespace PruebaTecnicaAPI.Routes;

public class ManejadorErrores(ILogger<ManejadorErrores> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext contexto, Exception error, CancellationToken cancelacion)
    {
        var (estado, errores) = error switch
        {
            ValidacionException validacion => (StatusCodes.Status422UnprocessableEntity, validacion.Errores),
            NoEncontradoException noEncontrado => (StatusCodes.Status404NotFound, UnError(noEncontrado.Message)),
            BadHttpRequestException => (StatusCodes.Status422UnprocessableEntity, UnError("La petición tiene un formato inválido")),
            _ => (StatusCodes.Status500InternalServerError, UnError("Ocurrió un error inesperado")),
        };

        if (estado == StatusCodes.Status500InternalServerError)
            logger.LogError(error, "Error no controlado en {Metodo} {Ruta}", contexto.Request.Method, contexto.Request.Path);

        contexto.Response.StatusCode = estado;
        await contexto.Response.WriteAsJsonAsync(new RespuestaError(errores), cancelacion);
        return true;
    }

    public static Task EscribirErrorDeEstadoAsync(StatusCodeContext contexto)
    {
        var respuesta = contexto.HttpContext.Response;
        var mensaje = respuesta.StatusCode switch
        {
            StatusCodes.Status404NotFound => "El recurso no existe",
            StatusCodes.Status405MethodNotAllowed => "Método no permitido",
            _ => "No se pudo procesar la petición",
        };

        return respuesta.WriteAsJsonAsync(new RespuestaError(UnError(mensaje)));
    }

    private static IReadOnlyList<ErrorDetalle> UnError(string mensaje) => [new ErrorDetalle(null, mensaje)];
}
