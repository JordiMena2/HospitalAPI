using System.Net;
using System.Net.Http.Json;
using HospitalAPI.Application.DTOs.Especialidades;
using HospitalAPI.Application.DTOs.Medicos;

namespace HospitalAPI.IntegrationTests;

[Collection(ApiCollection.Nombre)]
public class MedicosApiTests
{
    private readonly HttpClient _cliente;

    public MedicosApiTests(HospitalApiFactory fabrica)
    {
        _cliente = fabrica.CreateClient();
    }

    // ---------- Ayudantes ----------

    private static string Sufijo() => Guid.NewGuid().ToString("N")[..12];

    private static string CedulaNueva() =>
        Random.Shared.NextInt64(10_000_000_000, 100_000_000_000).ToString();

    private async Task<EspecialidadDto> CrearEspecialidadAsync(string prefijo = "Esp")
    {
        var respuesta = await _cliente.PostAsJsonAsync(
            "/api/especialidades", new { nombre = $"{prefijo}-{Sufijo()}" });

        Assert.Equal(HttpStatusCode.Created, respuesta.StatusCode);
        return (await respuesta.Content.ReadFromJsonAsync<EspecialidadDto>())!;
    }

    private Task<HttpResponseMessage> EnviarMedicoAsync(
        int especialidadId, string? cedula = null, string? exequatur = null)
    {
        return _cliente.PostAsJsonAsync("/api/medicos", new
        {
            nombre = "Laura",
            apellido = "Gomez",
            cedula = cedula ?? CedulaNueva(),
            exequatur = exequatur ?? $"EX-{Sufijo()}",
            especialidadId
        });
    }

    private async Task<MedicoDto> CrearMedicoAsync(int especialidadId)
    {
        var respuesta = await EnviarMedicoAsync(especialidadId);

        Assert.Equal(HttpStatusCode.Created, respuesta.StatusCode);
        return (await respuesta.Content.ReadFromJsonAsync<MedicoDto>())!;
    }

    // ---------- Crear ----------

    [Fact]
    public async Task Crear_ConEspecialidadActiva_DevuelveCreatedConElNombreDeLaEspecialidad()
    {
        var especialidad = await CrearEspecialidadAsync("Cardiologia");
        var cedula = CedulaNueva();
        var conGuiones = $"{cedula[..3]}-{cedula[3..10]}-{cedula[10..]}";

        var respuesta = await EnviarMedicoAsync(especialidad.Id, cedula: conGuiones);

        Assert.Equal(HttpStatusCode.Created, respuesta.StatusCode);
        Assert.NotNull(respuesta.Headers.Location);

        var medico = await respuesta.Content.ReadFromJsonAsync<MedicoDto>();
        Assert.NotNull(medico);
        Assert.True(medico!.Id > 0);
        Assert.Equal(cedula, medico.Cedula);
        Assert.Equal(especialidad.Id, medico.EspecialidadId);
        Assert.Equal(especialidad.Nombre, medico.Especialidad);
        Assert.True(medico.Activo);

        var lectura = await _cliente.GetFromJsonAsync<MedicoDto>($"/api/medicos/{medico.Id}");
        Assert.Equal(especialidad.Nombre, lectura!.Especialidad);
    }

    [Fact]
    public async Task Crear_ConEspecialidadInactiva_Devuelve400()
    {
        var especialidad = await CrearEspecialidadAsync();
        var borrado = await _cliente.DeleteAsync($"/api/especialidades/{especialidad.Id}");
        Assert.Equal(HttpStatusCode.NoContent, borrado.StatusCode);

        var respuesta = await EnviarMedicoAsync(especialidad.Id);

        Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
        var contenido = await respuesta.Content.ReadAsStringAsync();
        Assert.Contains("inactiva", contenido);
    }

    [Fact]
    public async Task Crear_ConEspecialidadInexistente_Devuelve400()
    {
        var respuesta = await EnviarMedicoAsync(999999);

        Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
    }

    [Fact]
    public async Task Crear_ConCedulaDuplicada_Devuelve409()
    {
        var especialidad = await CrearEspecialidadAsync();
        var cedula = CedulaNueva();
        var primero = await EnviarMedicoAsync(especialidad.Id, cedula: cedula);
        Assert.Equal(HttpStatusCode.Created, primero.StatusCode);

        var segundo = await EnviarMedicoAsync(especialidad.Id, cedula: cedula);

        Assert.Equal(HttpStatusCode.Conflict, segundo.StatusCode);
        var contenido = await segundo.Content.ReadAsStringAsync();
        Assert.Contains("cédula", contenido);
    }

    [Fact]
    public async Task Crear_ConExequaturDuplicado_Devuelve409()
    {
        var especialidad = await CrearEspecialidadAsync();
        var exequatur = $"EX-{Sufijo()}";
        var primero = await EnviarMedicoAsync(especialidad.Id, exequatur: exequatur);
        Assert.Equal(HttpStatusCode.Created, primero.StatusCode);

        var segundo = await EnviarMedicoAsync(especialidad.Id, exequatur: exequatur);

        Assert.Equal(HttpStatusCode.Conflict, segundo.StatusCode);
    }

    // ---------- Obtener y listar ----------

    [Fact]
    public async Task ObtenerPorId_Inexistente_Devuelve404()
    {
        var respuesta = await _cliente.GetAsync("/api/medicos/999999");

        Assert.Equal(HttpStatusCode.NotFound, respuesta.StatusCode);
    }

    [Fact]
    public async Task Listar_ConFiltroDeEspecialidad_DevuelveSoloLosDeEsaEspecialidad()
    {
        var especialidadA = await CrearEspecialidadAsync("A");
        var especialidadB = await CrearEspecialidadAsync("B");
        var medicoA = await CrearMedicoAsync(especialidadA.Id);
        var medicoB = await CrearMedicoAsync(especialidadB.Id);

        var lista = await _cliente.GetFromJsonAsync<List<MedicoDto>>(
            $"/api/medicos?especialidadId={especialidadA.Id}");

        Assert.Contains(lista!, m => m.Id == medicoA.Id);
        Assert.DoesNotContain(lista!, m => m.Id == medicoB.Id);
        Assert.All(lista!, m => Assert.Equal(especialidadA.Id, m.EspecialidadId));
    }

    // ---------- Actualizar ----------

    [Fact]
    public async Task Actualizar_ConsuMismoExequatur_Devuelve200()
    {
        var especialidad = await CrearEspecialidadAsync();
        var medico = await CrearMedicoAsync(especialidad.Id);

        var respuesta = await _cliente.PutAsJsonAsync($"/api/medicos/{medico.Id}", new
        {
            nombre = "Laura",
            apellido = "Gomez Perez",
            exequatur = medico.Exequatur,
            especialidadId = especialidad.Id
        });

        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
        var actualizado = await respuesta.Content.ReadFromJsonAsync<MedicoDto>();
        Assert.Equal("Gomez Perez", actualizado!.Apellido);
        Assert.Equal(medico.Cedula, actualizado.Cedula);
    }

    [Fact]
    public async Task Actualizar_CambiandoDeEspecialidad_LaReflejaEnLaRespuesta()
    {
        var especialidadA = await CrearEspecialidadAsync("A");
        var especialidadB = await CrearEspecialidadAsync("B");
        var medico = await CrearMedicoAsync(especialidadA.Id);

        var respuesta = await _cliente.PutAsJsonAsync($"/api/medicos/{medico.Id}", new
        {
            nombre = medico.Nombre,
            apellido = medico.Apellido,
            exequatur = medico.Exequatur,
            especialidadId = especialidadB.Id
        });

        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
        var actualizado = await respuesta.Content.ReadFromJsonAsync<MedicoDto>();
        Assert.Equal(especialidadB.Id, actualizado!.EspecialidadId);
        Assert.Equal(especialidadB.Nombre, actualizado.Especialidad);

        var lectura = await _cliente.GetFromJsonAsync<MedicoDto>($"/api/medicos/{medico.Id}");
        Assert.Equal(especialidadB.Nombre, lectura!.Especialidad);
    }

    [Fact]
    public async Task Actualizar_ConElExequaturDeOtroMedico_Devuelve409()
    {
        var especialidad = await CrearEspecialidadAsync();
        var primero = await CrearMedicoAsync(especialidad.Id);
        var segundo = await CrearMedicoAsync(especialidad.Id);

        var respuesta = await _cliente.PutAsJsonAsync($"/api/medicos/{segundo.Id}", new
        {
            nombre = segundo.Nombre,
            apellido = segundo.Apellido,
            exequatur = primero.Exequatur,
            especialidadId = especialidad.Id
        });

        Assert.Equal(HttpStatusCode.Conflict, respuesta.StatusCode);
    }

        // ---------- Regla entre módulos ----------

    [Fact]
    public async Task DesactivarEspecialidad_ConMedicosActivos_Devuelve409HastaQueSeDesactivaElMedico()
    {
        var especialidad = await CrearEspecialidadAsync("Ocupada");
        var medico = await CrearMedicoAsync(especialidad.Id);

        var bloqueada = await _cliente.DeleteAsync($"/api/especialidades/{especialidad.Id}");

        Assert.Equal(HttpStatusCode.Conflict, bloqueada.StatusCode);
        var contenido = await bloqueada.Content.ReadAsStringAsync();
        Assert.Contains("activos", contenido);

        var sigueActiva = await _cliente.GetFromJsonAsync<EspecialidadDto>(
            $"/api/especialidades/{especialidad.Id}");
        Assert.True(sigueActiva!.Activo);

        var medicoDesactivado = await _cliente.DeleteAsync($"/api/medicos/{medico.Id}");
        Assert.Equal(HttpStatusCode.NoContent, medicoDesactivado.StatusCode);

        var ahoraPermitida = await _cliente.DeleteAsync($"/api/especialidades/{especialidad.Id}");
        Assert.Equal(HttpStatusCode.NoContent, ahoraPermitida.StatusCode);
    }
}