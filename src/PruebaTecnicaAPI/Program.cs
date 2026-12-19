using System.Text.Encodings.Web;
using System.Text.Json.Serialization;
using System.Text.Unicode;
using PruebaTecnicaAPI.Database;
using PruebaTecnicaAPI.Routes;
using PruebaTecnicaAPI.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<ConexionBD>();
builder.Services.AddScoped<RarezasServices>();
builder.Services.AddScoped<ClasesServices>();
builder.Services.AddScoped<ArmasServices>();

builder.Services.ConfigureHttpJsonOptions(opciones =>
{
    opciones.SerializerOptions.Encoder = JavaScriptEncoder.Create(UnicodeRanges.All);
    opciones.SerializerOptions.NumberHandling = JsonNumberHandling.Strict;
});
builder.Services.Configure<RouteHandlerOptions>(opciones => opciones.ThrowOnBadRequest = true);
builder.Services.AddExceptionHandler<ManejadorErrores>();

builder.Services.AgregarDocumentacion();

var app = builder.Build();

app.UseExceptionHandler(_ => { });
app.UseStatusCodePages(ManejadorErrores.EscribirErrorDeEstadoAsync);
app.UseHttpsRedirection();

if (app.Environment.IsDevelopment())
    app.UsarDocumentacion();

app.MapGet("/", () => Results.Ok(new { mensaje = "API funcionando" })).ExcludeFromDescription();
app.MapRarezasRoutes();
app.MapClasesRoutes();
app.MapArmasRoutes();

app.Run();
