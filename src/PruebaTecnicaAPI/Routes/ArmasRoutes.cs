using System.ComponentModel;
using Microsoft.AspNetCore.Mvc;
using PruebaTecnicaAPI.Models;
using PruebaTecnicaAPI.Services;

namespace PruebaTecnicaAPI.Routes;

public static class ArmasRoutes
{
    public static void MapArmasRoutes(this IEndpointRouteBuilder app)
    {
        var rutas = app.MapGroup("/api/v1/weapons")
            .WithTags("Armas")
            .ConErrores(StatusCodes.Status500InternalServerError);

        rutas.MapGet("", async (
                ArmasServices servicio,
                [FromQuery(Name = "name"), Description("Solo armas cuyo nombre contenga este texto")] string? nombre = null,
                [FromQuery(Name = "classId"), Description("Solo armas que puede usar esta clase")] int? claseId = null,
                [FromQuery(Name = "rarityId"), Description("Solo armas de esta rareza")] int? rarezaId = null,
                [FromQuery(Name = "page"), Description("Número de página, desde 1")] int pagina = 1,
                [FromQuery(Name = "pageSize"), Description("Armas por página, de 1 a 100")] int tamanoPagina = 10) =>
                TypedResults.Ok(await servicio.ObtenerArmasAsync(nombre, claseId, rarezaId, pagina, tamanoPagina)))
            .WithSummary("Listado de armas")
            .WithDescription("Listado paginado con filtros opcionales. Cada arma incluye su rareza y sus clases con Id y nombre.")
            .ConErrores(StatusCodes.Status422UnprocessableEntity);

        rutas.MapGet("/{id:int}", async ([Description("Id del arma")] int id, ArmasServices servicio) =>
                TypedResults.Ok(await servicio.ObtenerArmaAsync(id)))
            .WithSummary("Ver un arma")
            .ConErrores(StatusCodes.Status404NotFound);

        rutas.MapPost("", async (ArmaRequest datos, ArmasServices servicio) =>
            {
                var arma = await servicio.CrearArmaAsync(datos);
                return TypedResults.Created($"/api/v1/weapons/{arma.Id}", arma);
            })
            .WithSummary("Crear un arma")
            .WithDescription("El precio debe estar dentro del rango de la rareza y el número de clases no puede pasar el máximo de la rareza.")
            .ConErrores(StatusCodes.Status422UnprocessableEntity);

        rutas.MapPut("/{id:int}", async ([Description("Id del arma")] int id, ArmaRequest datos, ArmasServices servicio) =>
                TypedResults.Ok(await servicio.EditarArmaAsync(id, datos)))
            .WithSummary("Editar un arma")
            .WithDescription("Mismas reglas que al crear. Reemplaza los datos, la rareza y las clases del arma.")
            .ConErrores(StatusCodes.Status404NotFound, StatusCodes.Status422UnprocessableEntity);

        rutas.MapDelete("/{id:int}", async ([Description("Id del arma")] int id, ArmasServices servicio) =>
            {
                await servicio.EliminarArmaAsync(id);
                return TypedResults.NoContent();
            })
            .WithSummary("Eliminar un arma")
            .WithDescription("Baja lógica: el arma queda inactiva, deja de aparecer en los GET y no cuenta para las reglas.")
            .ConErrores(StatusCodes.Status404NotFound);
    }
}
