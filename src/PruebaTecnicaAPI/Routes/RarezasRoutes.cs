using PruebaTecnicaAPI.Services;

namespace PruebaTecnicaAPI.Routes;

public static class RarezasRoutes
{
    public static void MapRarezasRoutes(this IEndpointRouteBuilder app)
    {
        var rutas = app.MapGroup("/api/v1/rarities");

        rutas.MapGet("", async (RarezasServices servicio) =>
            Results.Ok(await servicio.ObtenerRarezasAsync()));
    }
}
