using Microsoft.AspNetCore.Mvc;
using PruebaTecnicaAPI.Models;
using PruebaTecnicaAPI.Services;

namespace PruebaTecnicaAPI.Routes;

public static class ArmasRoutes
{
    public static void MapArmasRoutes(this IEndpointRouteBuilder app)
    {
        var rutas = app.MapGroup("/api/v1/weapons");

        rutas.MapGet("", async (
            [FromQuery(Name = "name")] string? nombre,
            [FromQuery(Name = "classId")] int? claseId,
            [FromQuery(Name = "rarityId")] int? rarezaId,
            [FromQuery(Name = "page")] int? pagina,
            [FromQuery(Name = "pageSize")] int? tamanoPagina,
            ArmasServices servicio) =>
            Results.Ok(await servicio.ObtenerArmasAsync(nombre, claseId, rarezaId, pagina ?? 1, tamanoPagina ?? 10)));

        rutas.MapGet("/{id:int}", async (int id, ArmasServices servicio) =>
            Results.Ok(await servicio.ObtenerArmaAsync(id)));

        rutas.MapPost("", async (ArmaRequest datos, ArmasServices servicio) =>
        {
            var arma = await servicio.CrearArmaAsync(datos);
            return Results.Created($"/api/v1/weapons/{arma.Id}", arma);
        });

        rutas.MapPut("/{id:int}", async (int id, ArmaRequest datos, ArmasServices servicio) =>
            Results.Ok(await servicio.EditarArmaAsync(id, datos)));

        rutas.MapDelete("/{id:int}", async (int id, ArmasServices servicio) =>
        {
            await servicio.EliminarArmaAsync(id);
            return Results.NoContent();
        });
    }
}
