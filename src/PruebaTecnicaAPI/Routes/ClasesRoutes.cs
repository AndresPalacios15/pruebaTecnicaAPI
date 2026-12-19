using System.ComponentModel;
using PruebaTecnicaAPI.Models;
using PruebaTecnicaAPI.Services;

namespace PruebaTecnicaAPI.Routes;

public static class ClasesRoutes
{
    public static void MapClasesRoutes(this IEndpointRouteBuilder app)
    {
        var rutas = app.MapGroup("/api/v1/classes")
            .WithTags("Clases")
            .ConErrores(StatusCodes.Status500InternalServerError);

        rutas.MapGet("", async (ClasesServices servicio) =>
                TypedResults.Ok(await servicio.ObtenerClasesAsync()))
            .WithSummary("Listado de clases");

        rutas.MapGet("/{id:int}", async ([Description("Id de la clase")] int id, ClasesServices servicio) =>
                TypedResults.Ok(await servicio.ObtenerClaseAsync(id)))
            .WithSummary("Ver una clase")
            .ConErrores(StatusCodes.Status404NotFound);

        rutas.MapPost("", async (ClaseRequest datos, ClasesServices servicio) =>
            {
                var clase = await servicio.CrearClaseAsync(datos);
                return TypedResults.Created($"/api/v1/classes/{clase.Id}", clase);
            })
            .WithSummary("Crear una clase")
            .WithDescription("El nombre es requerido, de máximo 50 caracteres y único entre todas las clases.")
            .ConErrores(StatusCodes.Status422UnprocessableEntity);

        rutas.MapPut("/{id:int}", async ([Description("Id de la clase")] int id, ClaseRequest datos, ClasesServices servicio) =>
                TypedResults.Ok(await servicio.EditarClaseAsync(id, datos)))
            .WithSummary("Editar una clase")
            .WithDescription("Mismas reglas que al crear. Reemplaza el nombre y la descripción.")
            .ConErrores(StatusCodes.Status404NotFound, StatusCodes.Status422UnprocessableEntity);

        rutas.MapDelete("/{id:int}", async ([Description("Id de la clase")] int id, ClasesServices servicio) =>
            {
                await servicio.EliminarClaseAsync(id);
                return TypedResults.NoContent();
            })
            .WithSummary("Eliminar una clase")
            .WithDescription("Responde 422 si la clase tiene armas asignadas. Se puede eliminar después de quitársela a sus armas o de eliminarlas.")
            .ConErrores(StatusCodes.Status404NotFound, StatusCodes.Status422UnprocessableEntity);
    }
}
