using System.Net;
using System.Net.Http.Json;
using HospitalAPI.Application.DTOs.Especialidades;

namespace HospitalAPI.IntegrationTests;

[Collection(ApiCollection.Nombre)]
public class EspecialidadesApiTests
{
    private readonly HttpClient _cliente;

    public EspecialidadesApiTests(HospitalApiFactory fabrica)
    {
        _cliente = fabrica.CreateClient();
    }

    private static string NombreUnico(string prefijo) => $"{prefijo}-{Guid.NewGuid():N}";

    private async Task<EspecialidadDto> CrearAsync(string nombre, string? descripcion = null)
    {
        var respuesta = await _cliente.PostAsJsonAsync("/api/especialidades", new { nombre, descripcion });

        Assert.Equal(HttpStatusCode.Created, respuesta.StatusCode);

        var creada = await respuesta.Content.ReadFromJsonAsync<EspecialidadDto>();
        Assert.NotNull(creada);
        return creada!;
    }

    [Fact]
    public async Task Crear_DevuelveCreatedYSePuedeLeerDeVuelta()
    {
        var nombre = NombreUnico("Cardiologia");

        var respuesta = await _cliente.PostAsJsonAsync(
            "/api/especialidades", new { nombre, descripcion = "Corazon" });

        Assert.Equal(HttpStatusCode.Created, respuesta.StatusCode);
        Assert.NotNull(respuesta.Headers.Location);

        var creada = await respuesta.Content.ReadFromJsonAsync<EspecialidadDto>();
        Assert.NotNull(creada);
        Assert.True(creada!.Id > 0);
        Assert.True(creada.Activo);

        var lectura = await _cliente.GetAsync($"/api/especialidades/{creada.Id}");

        Assert.Equal(HttpStatusCode.OK, lectura.StatusCode);
        var leida = await lectura.Content.ReadFromJsonAsync<EspecialidadDto>();
        Assert.Equal(nombre, leida!.Nombre);
        Assert.Equal("Corazon", leida.Descripcion);
    }

    [Fact]
    public async Task Crear_ConNombreDuplicadoEnOtraCapitalizacion_Devuelve409()
    {
        var nombre = NombreUnico("Pediatria");
        await CrearAsync(nombre);

        var respuesta = await _cliente.PostAsJsonAsync(
            "/api/especialidades", new { nombre = nombre.ToUpperInvariant() });

        Assert.Equal(HttpStatusCode.Conflict, respuesta.StatusCode);
        var contenido = await respuesta.Content.ReadAsStringAsync();
        Assert.Contains("Ya existe", contenido);
    }

    [Fact]
    public async Task Crear_ConNombreVacio_Devuelve400()
    {
        var respuesta = await _cliente.PostAsJsonAsync("/api/especialidades", new { nombre = "   " });

        Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
    }

    [Fact]
    public async Task ObtenerPorId_Inexistente_Devuelve404()
    {
        var respuesta = await _cliente.GetAsync("/api/especialidades/999999");

        Assert.Equal(HttpStatusCode.NotFound, respuesta.StatusCode);
    }

    [Fact]
    public async Task Desactivar_LaOcultaDelListadoNormalPeroNoDelCompleto()
    {
        var creada = await CrearAsync(NombreUnico("Neurologia"));

        var borrado = await _cliente.DeleteAsync($"/api/especialidades/{creada.Id}");
        Assert.Equal(HttpStatusCode.NoContent, borrado.StatusCode);

        var activas = await _cliente.GetFromJsonAsync<List<EspecialidadDto>>("/api/especialidades");
        Assert.DoesNotContain(activas!, e => e.Id == creada.Id);

        var todas = await _cliente.GetFromJsonAsync<List<EspecialidadDto>>(
            "/api/especialidades?soloActivos=false");
        var desactivada = Assert.Single(todas!, e => e.Id == creada.Id);
        Assert.False(desactivada.Activo);
    }
}