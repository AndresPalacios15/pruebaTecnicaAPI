using PruebaTecnicaAPI.Services;

namespace PruebaTecnicaAPI.Routes;

public static class RarezasRoutes
{
    public static void MapRarezasRoutes(this IEndpointRouteBuilder app)
    {
        var rutas = app.MapGroup("/api/v1/rarities")
            .WithTags("Rarezas")
            .ConErrores(StatusCodes.Status500InternalServerError);

        rutas.MapGet("", async (RarezasServices servicio) =>
                TypedResults.Ok(await servicio.ObtenerRarezasAsync()))
            .WithSummary("Listado de rarezas")
            .WithDescription("Catálogo de solo lectura con el rango de precio y el máximo de clases de cada rareza.");
    }
}
