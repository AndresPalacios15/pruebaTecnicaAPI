using System.Globalization;
using System.Text.RegularExpressions;
using PruebaTecnicaAPI.Tests.Soporte;
using Reqnroll;
using Xunit;

namespace PruebaTecnicaAPI.Tests.Pasos;

[Binding]
public class PasosArmas(ContextoEscenario contexto)
{
    private const string ClasePorDefecto = "Guerrero";

    [Given(@"^existe el arma ""([^""]+)"" que (?:solo puede|pueden) usar (?:la clase |las clases )?(.+)$")]
    public Task ExisteElArma(string nombre, string lista) => CrearArmaAsync(nombre, null, lista);

    [Given(@"^existe el arma ""([^""]+)"" (\p{L}+) que (?:solo puede|pueden) usar (?:la clase |las clases )?(.+)$")]
    public Task ExisteElArmaDeRareza(string nombre, string rareza, string lista) => CrearArmaAsync(nombre, rareza, lista);

    private async Task CrearArmaAsync(string nombre, string? rareza, string lista)
    {
        var clases = new List<int>();
        foreach (var clase in PasosHttp.Nombres(lista))
            clases.Add(await BaseDeDatos.ObtenerOCrearClaseAsync(clase));

        var catalogo = string.IsNullOrEmpty(rareza)
            ? await BaseDeDatos.RarezaQuePermiteAsync(clases.Count)
            : await BaseDeDatos.RarezaAsync(rareza);

        await BaseDeDatos.CrearArmaAsync(nombre, catalogo, clases);
        contexto.UltimaArma = nombre;
    }

    [Given(@"^existen las armas (.+)$")]
    public async Task ExistenLasArmas(string lista)
    {
        var clase = await BaseDeDatos.ObtenerOCrearClaseAsync(ClasePorDefecto);
        foreach (Match arma in Regex.Matches(lista, @"""([^""]+)"" (\p{L}+)"))
            await BaseDeDatos.CrearArmaAsync(arma.Groups[1].Value, await BaseDeDatos.RarezaAsync(arma.Groups[2].Value), [clase]);
    }

    [Given(@"^existen (\d+) armas$")]
    public async Task ExistenArmas(int cantidad)
    {
        var clase = await BaseDeDatos.ObtenerOCrearClaseAsync(ClasePorDefecto);
        var rareza = await BaseDeDatos.RarezaQuePermiteAsync(1);
        for (var numero = 1; numero <= cantidad; numero++)
            await BaseDeDatos.CrearArmaAsync($"Arma {numero:00}", rareza, [clase]);
    }

    [Given(@"^edito el arma ""([^""]+)"" para que solo la use ""([^""]+)""$")]
    public async Task EditoElArma(string nombre, string clase)
    {
        var arma = await BaseDeDatos.ArmaExistenteAsync(nombre);
        var claseId = await BaseDeDatos.IdDeClaseExistenteAsync(clase);
        await contexto.EnviarAsync(HttpMethod.Put, $"/api/v1/weapons/{arma.Id}", new
        {
            name = arma.Nombre,
            description = arma.Descripcion,
            price = arma.Precio,
            rarityId = arma.RarezaId,
            classes = new[] { claseId },
        });
        Assert.True(contexto.Status == 200, $"No se pudo editar el arma: {contexto.Texto}");
    }

    [Given(@"^elimino el arma ""([^""]+)""$")]
    public async Task EliminoElArma(string nombre)
    {
        var arma = await BaseDeDatos.ArmaExistenteAsync(nombre);
        await contexto.EnviarAsync(HttpMethod.Delete, $"/api/v1/weapons/{arma.Id}");
        Assert.True(contexto.Status == 204, $"No se pudo eliminar el arma: {contexto.Texto}");
    }

    [Given(@"^tengo datos para crear el arma ""([^""]+)"" (\p{L}+) con precio ([\d.]+) para todas esas clases$")]
    public async Task TengoDatosParaTodasEsasClases(string nombre, string rareza, string precio) =>
        contexto.Cuerpo = Arma(nombre, (await BaseDeDatos.RarezaAsync(rareza)).Id, precio, contexto.ClasesCreadas);

    [Given(@"^tengo datos para crear el arma ""([^""]+)"" (\p{L}+) con precio ([\d.]+) para ("".+)$")]
    public async Task TengoDatosParaLasClases(string nombre, string rareza, string precio, string lista) =>
        contexto.Cuerpo = Arma(nombre, (await BaseDeDatos.RarezaAsync(rareza)).Id, precio, await IdsDeClasesAsync(lista));

    [Given(@"^tengo datos para crear el arma ""([^""]+)"" (\p{L}+) con precio ([\d.]+) para la clase (\d+)$")]
    public async Task TengoDatosParaLaClaseConId(string nombre, string rareza, string precio, int claseId) =>
        contexto.Cuerpo = Arma(nombre, (await BaseDeDatos.RarezaAsync(rareza)).Id, precio, [claseId]);

    [Given(@"^tengo datos para crear el arma ""([^""]+)"" (\p{L}+) con precio ([\d.]+) sin clases$")]
    public async Task TengoDatosSinClases(string nombre, string rareza, string precio) =>
        contexto.Cuerpo = Arma(nombre, (await BaseDeDatos.RarezaAsync(rareza)).Id, precio, []);

    [Given(@"^tengo datos para crear el arma ""([^""]+)"" con la rareza (\d+) para ("".+)$")]
    public async Task TengoDatosConLaRareza(string nombre, int rarezaId, string lista) =>
        contexto.Cuerpo = Arma(nombre, rarezaId, "10.00", await IdsDeClasesAsync(lista));

    [Given(@"^tengo datos para editarla como (\p{L}+) con precio ([\d.]+) solo para ("".+)$")]
    public async Task TengoDatosParaEditarlaSoloPara(string rareza, string precio, string lista)
    {
        var arma = await BaseDeDatos.ArmaExistenteAsync(contexto.UltimaArma!);
        contexto.Cuerpo = Arma(arma.Nombre, (await BaseDeDatos.RarezaAsync(rareza)).Id, precio, await IdsDeClasesAsync(lista));
    }

    [Given(@"^tengo datos para editarla como (\p{L}+) con precio ([\d.]+) sin cambiar sus clases$")]
    public async Task TengoDatosParaEditarlaSinCambiarClases(string rareza, string precio)
    {
        var arma = await BaseDeDatos.ArmaExistenteAsync(contexto.UltimaArma!);
        contexto.Cuerpo = Arma(arma.Nombre, (await BaseDeDatos.RarezaAsync(rareza)).Id, precio, arma.Clases.Select(clase => clase.Id).ToList());
    }

    [When(@"^hago un GET a /api/v1/weapons filtrando por la clase ""([^""]+)""$")]
    public async Task HagoUnGetFiltrandoPorClase(string clase) =>
        await contexto.EnviarAsync(HttpMethod.Get, $"/api/v1/weapons?classId={await BaseDeDatos.IdDeClaseExistenteAsync(clase)}");

    [When(@"^hago un GET a /api/v1/weapons con name ""([^""]*)"" y la rareza ""([^""]+)""$")]
    public async Task HagoUnGetConNombreYRareza(string nombre, string rareza) =>
        await contexto.EnviarAsync(HttpMethod.Get,
            $"/api/v1/weapons?name={Uri.EscapeDataString(nombre)}&rarityId={(await BaseDeDatos.RarezaAsync(rareza)).Id}");

    [When(@"^hago un GET a /api/v1/weapons con page (-?\d+) y pageSize (-?\d+)$")]
    public Task HagoUnGetPaginado(int pagina, int tamano) =>
        contexto.EnviarAsync(HttpMethod.Get, $"/api/v1/weapons?page={pagina}&pageSize={tamano}");

    [Then(@"^el arma ""([^""]+)"" debería mostrar la rareza ""([^""]+)"" y las clases (.+) con su nombre$")]
    public async Task ElArmaDeberiaMostrar(string nombre, string rareza, string lista)
    {
        var recibida = contexto.Elementos().Single(arma => (string)arma!["name"]! == nombre)!;
        var catalogo = await BaseDeDatos.RarezaAsync(rareza);
        Assert.Equal(catalogo.Id, (int)recibida["rarity"]!["id"]!);
        Assert.Equal(catalogo.Nombre, (string?)recibida["rarity"]!["name"]);
        Assert.Equal(await ClasesEsperadasAsync(lista), ClasesRecibidas(recibida));
    }

    [Then(@"^debería ver solo (.+)$")]
    public void DeberiaVerSolo(string lista)
    {
        var esperadas = PasosHttp.Nombres(lista);
        Assert.Equal(esperadas.Order(), contexto.Elementos().Select(arma => (string)arma!["name"]!).Order());
        Assert.Equal(esperadas.Count, (int)contexto.Json!["totalCount"]!);
    }

    [Then(@"^debería recibir (\d+) armas$")]
    public void DeberiaRecibirArmas(int cantidad) =>
        Assert.Equal(cantidad, contexto.Elementos().Count);

    [Then(@"^totalCount debería ser (\d+)$")]
    public void TotalCountDeberiaSer(int total) =>
        Assert.Equal(total, (int)contexto.Json!["totalCount"]!);

    [Then(@"^debería ver su precio, la rareza ""([^""]+)"" y la clase ""([^""]+)"" con sus nombres$")]
    public async Task DeberiaVerSuPrecioRarezaYClase(string rareza, string clase)
    {
        var arma = await BaseDeDatos.ArmaExistenteAsync((string)contexto.Json!["name"]!);
        var catalogo = await BaseDeDatos.RarezaAsync(rareza);
        Assert.Equal(contexto.IdSolicitado, arma.Id);
        Assert.Equal(arma.Precio, (decimal)contexto.Json["price"]!);
        Assert.Equal(catalogo.Id, (int)contexto.Json["rarity"]!["id"]!);
        Assert.Equal(catalogo.Nombre, (string?)contexto.Json["rarity"]!["name"]);
        Assert.Equal(await ClasesEsperadasAsync($"\"{clase}\""), ClasesRecibidas(contexto.Json));
    }

    [Then(@"^el arma ""([^""]+)"" debería existir en la base de datos ligada a las (\d+) clases$")]
    public async Task ElArmaDeberiaExistirLigada(string nombre, int cantidad)
    {
        var arma = await BaseDeDatos.ArmaExistenteAsync(nombre);
        Assert.True(arma.Activa);
        Assert.Equal((int)contexto.Json!["id"]!, arma.Id);
        Assert.Equal(cantidad, arma.Clases.Count);
        Assert.Equal(contexto.ClasesCreadas.Order(), arma.Clases.Select(clase => clase.Id).Order());
    }

    [Then(@"^en la base de datos ""([^""]+)"" debería ser (\p{L}+), costar ([\d.]+) y solo usarla (.+)$")]
    public async Task EnLaBaseDeberiaSer(string nombre, string rareza, string precio, string lista)
    {
        var arma = await BaseDeDatos.ArmaExistenteAsync(nombre);
        Assert.Equal((await BaseDeDatos.RarezaAsync(rareza)).Nombre, arma.Rareza);
        Assert.Equal(decimal.Parse(precio, CultureInfo.InvariantCulture), arma.Precio);
        Assert.Equal(PasosHttp.Nombres(lista).Order(), arma.Clases.Select(clase => clase.Nombre).Order());
    }

    [Then(@"^en la base de datos ""([^""]+)"" debería seguir siendo (\p{L}+)$")]
    public async Task EnLaBaseDeberiaSeguirSiendo(string nombre, string rareza)
    {
        var arma = await BaseDeDatos.ArmaExistenteAsync(nombre);
        Assert.Equal((await BaseDeDatos.RarezaAsync(rareza)).Nombre, arma.Rareza);
    }

    [Then(@"^el arma ""([^""]+)"" no debería existir en la base de datos$")]
    public async Task ElArmaNoDeberiaExistir(string nombre) =>
        Assert.Equal(0, await BaseDeDatos.ArmasActivasConNombreAsync(nombre));

    [Then(@"^el arma ""([^""]+)"" debería seguir en la base de datos como inactiva$")]
    public async Task ElArmaDeberiaSeguirComoInactiva(string nombre)
    {
        var arma = await BaseDeDatos.ArmaExistenteAsync(nombre);
        Assert.False(arma.Activa);
    }

    private static object Arma(string nombre, int rarezaId, string precio, IEnumerable<int> clases) => new
    {
        name = nombre,
        description = $"Descripción de {nombre}",
        price = decimal.Parse(precio, CultureInfo.InvariantCulture),
        rarityId = rarezaId,
        classes = clases.ToArray(),
    };

    private static async Task<List<int>> IdsDeClasesAsync(string lista)
    {
        var ids = new List<int>();
        foreach (var clase in PasosHttp.Nombres(lista))
            ids.Add(await BaseDeDatos.IdDeClaseExistenteAsync(clase));
        return ids;
    }

    private static async Task<List<string>> ClasesEsperadasAsync(string lista)
    {
        var clases = new List<string>();
        foreach (var clase in PasosHttp.Nombres(lista))
            clases.Add($"{await BaseDeDatos.IdDeClaseExistenteAsync(clase)}:{clase}");
        return clases.Order().ToList();
    }

    private static List<string> ClasesRecibidas(System.Text.Json.Nodes.JsonNode arma) =>
        arma["classes"]!.AsArray().Select(clase => $"{(int)clase!["id"]!}:{(string)clase["name"]!}").Order().ToList();
}
