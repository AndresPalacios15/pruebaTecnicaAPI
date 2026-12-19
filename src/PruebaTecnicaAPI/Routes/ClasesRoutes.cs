using PruebaTecnicaAPI.Models;
using PruebaTecnicaAPI.Services;

namespace PruebaTecnicaAPI.Routes;

public static class ClasesRoutes
{
    public static void MapClasesRoutes(this IEndpointRouteBuilder app)
    {
        var rutas = app.MapGroup("/api/v1/classes");

        rutas.MapGet("", async (ClasesServices servicio) =>
            Results.Ok(await servicio.ObtenerClasesAsync()));

        rutas.MapGet("/{id:int}", async (int id, ClasesServices servicio) =>
            Results.Ok(await servicio.ObtenerClaseAsync(id)));

        rutas.MapPost("", async (ClaseRequest datos, ClasesServices servicio) =>
        {
            var clase = await servicio.CrearClaseAsync(datos);
            return Results.Created($"/api/v1/classes/{clase.Id}", clase);
        });

        rutas.MapPut("/{id:int}", async (int id, ClaseRequest datos, ClasesServices servicio) =>
            Results.Ok(await servicio.EditarClaseAsync(id, datos)));

        rutas.MapDelete("/{id:int}", async (int id, ClasesServices servicio) =>
        {
            await servicio.EliminarClaseAsync(id);
            return Results.NoContent();
        });
    }
}
