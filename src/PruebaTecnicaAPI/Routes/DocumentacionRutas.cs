using System.Text.Json.Nodes;
using PruebaTecnicaAPI.Models;

namespace PruebaTecnicaAPI.Routes;

public static class DocumentacionRutas
{
    private static readonly Dictionary<Type, string> Ejemplos = new()
    {
        [typeof(ClaseRequest)] = """
            { "name": "Mago", "description": "Domina la magia arcana" }
            """,
        [typeof(ArmaRequest)] = """
            { "name": "Bastón de fuego", "description": "Lanza bolas de fuego", "price": 1200.00, "rarityId": 3, "classes": [3, 4] }
            """,
    };

    public static void AgregarDocumentacion(this IServiceCollection servicios)
    {
        servicios.AddOpenApi(opciones =>
        {
            opciones.AddDocumentTransformer((documento, _, _) =>
            {
                documento.Info.Title = "Armería API";
                documento.Info.Version = "v1";
                documento.Info.Description =
                    "API para administrar la armería de un juego de rol: rarezas, clases y armas. " +
                    "Todos los errores responden con el formato solicitado.";
                return Task.CompletedTask;
            });

            opciones.AddSchemaTransformer((esquema, contexto, _) =>
            {
                if (Ejemplos.TryGetValue(contexto.JsonTypeInfo.Type, out var ejemplo))
                    esquema.Examples = [JsonNode.Parse(ejemplo)!];
                return Task.CompletedTask;
            });
        });
    }

    public static void UsarDocumentacion(this WebApplication app)
    {
        app.MapOpenApi();
        app.UseSwaggerUI(opciones =>
        {
            opciones.SwaggerEndpoint("/openapi/v1.json", "Armería RPG API v1");
            opciones.DocumentTitle = "Armería RPG API";
        });
    }

    public static TBuilder ConErrores<TBuilder>(this TBuilder builder, params int[] estados)
        where TBuilder : IEndpointConventionBuilder
    {
        foreach (var estado in estados)
            builder.WithMetadata(new ProducesResponseTypeMetadata(estado, typeof(RespuestaError), ["application/json"]));

        return builder;
    }
}
