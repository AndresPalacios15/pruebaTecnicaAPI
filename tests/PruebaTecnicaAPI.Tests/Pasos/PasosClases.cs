using PruebaTecnicaAPI.Tests.Soporte;
using Reqnroll;
using Xunit;

namespace PruebaTecnicaAPI.Tests.Pasos;

[Binding]
public class PasosClases(ContextoEscenario contexto)
{
    [Given(@"^existen las clases (.+)$")]
    public async Task ExistenLasClases(string lista)
    {
        foreach (var nombre in PasosHttp.Nombres(lista))
            contexto.ClasesCreadas.Add(await BaseDeDatos.CrearClaseAsync(nombre));
    }

    [Given(@"^existe la clase ""([^""]+)""(?: sin armas)?$")]
    public async Task ExisteLaClase(string nombre)
    {
        contexto.ClasesCreadas.Add(await BaseDeDatos.CrearClaseAsync(nombre));
        contexto.UltimaClase = nombre;
    }

    [Given(@"^tengo datos para crear una clase con nombre ""([^""]+)""$")]
    public void TengoDatosParaCrearUnaClase(string nombre) =>
        contexto.Cuerpo = new { name = nombre, description = $"Descripción de {nombre}" };

    [Given(@"^tengo datos para crear una clase sin nombre$")]
    public void TengoDatosParaCrearUnaClaseSinNombre() =>
        contexto.Cuerpo = new { description = "Clase sin nombre" };

    [Given(@"^tengo datos para editarla con nombre ""([^""]+)""$")]
    public async Task TengoDatosParaEditarla(string nombre) =>
        contexto.Cuerpo = new { name = nombre, description = await DescripcionDeUltimaClaseAsync() };

    [Given(@"^tengo datos para editarla con nombre vacío$")]
    public async Task TengoDatosParaEditarlaConNombreVacio() =>
        contexto.Cuerpo = new { name = "", description = await DescripcionDeUltimaClaseAsync() };

    [Then(@"^debería ver las clases (.+)$")]
    public void DeberiaVerLasClases(string lista) =>
        Assert.Equal(PasosHttp.Nombres(lista).Order(), contexto.Elementos().Select(clase => (string)clase!["name"]!).Order());

    [Then(@"^debería ver el nombre y la descripción de la clase$")]
    public async Task DeberiaVerElNombreYLaDescripcion()
    {
        var clase = await BaseDeDatos.ClasePorIdAsync(contexto.IdSolicitado!.Value);
        Assert.NotNull(clase);
        Assert.Equal(clase.Id, (int)contexto.Json!["id"]!);
        Assert.Equal(clase.Nombre, (string?)contexto.Json["name"]);
        Assert.Equal(clase.Descripcion, (string?)contexto.Json["description"]);
    }

    [Then(@"^la clase ""([^""]+)"" debería (?:existir|seguir existiendo)(?: en la base de datos)?$")]
    public async Task LaClaseDeberiaExistir(string nombre)
    {
        var id = await BaseDeDatos.IdDeClaseAsync(nombre);
        Assert.True(id.HasValue, $"La clase \"{nombre}\" no está en la base de datos");

        if (contexto.Status == 201)
            Assert.Equal(id, (int?)contexto.Json!["id"]);
    }

    [Then(@"^la clase ""([^""]+)"" no debería existir en la base de datos$")]
    public async Task LaClaseNoDeberiaExistir(string nombre) =>
        Assert.Null(await BaseDeDatos.IdDeClaseAsync(nombre));

    [Then(@"^en la base de datos la clase debería (?:llamarse|seguir llamándose) ""([^""]+)""$")]
    public async Task EnLaBaseLaClaseDeberiaLlamarse(string nombre)
    {
        var clase = await BaseDeDatos.ClasePorIdAsync(contexto.IdSolicitado!.Value);
        Assert.Equal(nombre, clase?.Nombre);
    }

    private async Task<string?> DescripcionDeUltimaClaseAsync()
    {
        var id = await BaseDeDatos.IdDeClaseExistenteAsync(contexto.UltimaClase!);
        return (await BaseDeDatos.ClasePorIdAsync(id))?.Descripcion;
    }
}
