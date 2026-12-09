using HospitalAPI.Application.DTOs.Pacientes;
using HospitalAPI.Application.Exceptions;
using HospitalAPI.Application.Interfaces;
using HospitalAPI.Application.Services;
using HospitalAPI.Domain.Entities;
using HospitalAPI.Domain.Enums;
using Moq;

namespace HospitalAPI.UnitTests.Services;

public class PacienteServiceTests
{
    private readonly Mock<IPacienteRepository> _repositorio = new();
    private readonly PacienteService _servicio;

    public PacienteServiceTests()
    {
        _servicio = new PacienteService(_repositorio.Object);
    }

    private static CrearPacienteDto DtoValido(string cedula = "00112345678") => new(
        "Juan", "Perez", cedula, new DateOnly(1990, 5, 20), Sexo.Masculino, null, null, null);

    private static Paciente PacienteExistente() => new()
    {
        Id = 1,
        Nombre = "Juan",
        Apellido = "Perez",
        Cedula = "00112345678",
        FechaNacimiento = new DateOnly(1990, 5, 20),
        Sexo = Sexo.Masculino,
        Telefono = "8095551234",
        Email = "juan@example.com",
        Direccion = "Calle Ficticia 1"
    };

    private void PacienteNoExiste(int id)
    {
        _repositorio
            .Setup(r => r.ObtenerPorIdAsync(id, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Paciente?)null);
    }

    // ---------- Crear ----------

    [Fact]
    public async Task Crear_ConDatosValidos_NormalizaCedulaYGuarda()
    {
        Paciente? guardado = null;
        _repositorio
            .Setup(r => r.ExisteCedulaAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);
        _repositorio
            .Setup(r => r.AgregarAsync(It.IsAny<Paciente>(), It.IsAny<CancellationToken>()))
            .Callback<Paciente, CancellationToken>((p, _) => guardado = p)
            .Returns(Task.CompletedTask);

        var resultado = await _servicio.CrearAsync(DtoValido("001-1234567-8"));

        Assert.NotNull(guardado);
        Assert.Equal("00112345678", guardado!.Cedula);
        Assert.Equal("00112345678", resultado.Cedula);
        Assert.True(resultado.Activo);
        _repositorio.Verify(r => r.GuardarCambiosAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Crear_ConCedulaDuplicada_LanzaConflicto()
    {
        _repositorio
            .Setup(r => r.ExisteCedulaAsync("00112345678", It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        await Assert.ThrowsAsync<ConflictoException>(() => _servicio.CrearAsync(DtoValido()));

        _repositorio.Verify(
            r => r.AgregarAsync(It.IsAny<Paciente>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Theory]
    [InlineData("123")]
    [InlineData("")]
    [InlineData("0011234567a")]
    [InlineData("001123456789")]
    public async Task Crear_ConCedulaInvalida_LanzaValidacion(string cedula)
    {
        await Assert.ThrowsAsync<ValidacionException>(() => _servicio.CrearAsync(DtoValido(cedula)));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task Crear_SinNombre_LanzaValidacion(string nombre)
    {
        var dto = DtoValido() with { Nombre = nombre };

        await Assert.ThrowsAsync<ValidacionException>(() => _servicio.CrearAsync(dto));
    }

    [Fact]
    public async Task Crear_ConFechaNacimientoFutura_LanzaValidacion()
    {
        var manana = DateOnly.FromDateTime(DateTime.UtcNow).AddDays(1);
        var dto = DtoValido() with { FechaNacimiento = manana };

        await Assert.ThrowsAsync<ValidacionException>(() => _servicio.CrearAsync(dto));
    }

    [Fact]
    public async Task Crear_ConSexoInexistente_LanzaValidacion()
    {
        var dto = DtoValido() with { Sexo = (Sexo)7 };

        await Assert.ThrowsAsync<ValidacionException>(() => _servicio.CrearAsync(dto));
    }

    // ---------- Obtener ----------

    [Fact]
    public async Task ObtenerPorId_Inexistente_LanzaNoEncontrado()
    {
        PacienteNoExiste(999);

        await Assert.ThrowsAsync<RecursoNoEncontradoException>(() => _servicio.ObtenerPorIdAsync(999));
    }

    // ---------- Actualizar ----------

    [Fact]
    public async Task Actualizar_ModificaCamposPeroNoLaCedula()
    {
        var paciente = PacienteExistente();
        _repositorio
            .Setup(r => r.ObtenerPorIdAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(paciente);
        var dto = new ActualizarPacienteDto(
            "Juan Carlos", "Perez", new DateOnly(1990, 5, 20), Sexo.Masculino, "8095559999", null, null);

        var resultado = await _servicio.ActualizarAsync(1, dto);

        Assert.Equal("Juan Carlos", resultado.Nombre);
        Assert.Equal("8095559999", resultado.Telefono);
        Assert.Null(resultado.Email);
        Assert.Equal("00112345678", resultado.Cedula);
        _repositorio.Verify(r => r.GuardarCambiosAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Actualizar_Inexistente_LanzaNoEncontradoYNoGuarda()
    {
        PacienteNoExiste(999);
        var dto = new ActualizarPacienteDto(
            "Ana", "Lopez", new DateOnly(1992, 1, 15), Sexo.Femenino, null, null, null);

        await Assert.ThrowsAsync<RecursoNoEncontradoException>(() => _servicio.ActualizarAsync(999, dto));

        _repositorio.Verify(r => r.GuardarCambiosAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    // ---------- Desactivar ----------

    [Fact]
    public async Task Desactivar_PacienteExistente_LoMarcaInactivoYGuarda()
    {
        var paciente = PacienteExistente();
        _repositorio
            .Setup(r => r.ObtenerPorIdAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(paciente);

        await _servicio.DesactivarAsync(1);

        Assert.False(paciente.Activo);
        _repositorio.Verify(r => r.GuardarCambiosAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Desactivar_Inexistente_LanzaNoEncontrado()
    {
        PacienteNoExiste(999);

        await Assert.ThrowsAsync<RecursoNoEncontradoException>(() => _servicio.DesactivarAsync(999));
    }
}