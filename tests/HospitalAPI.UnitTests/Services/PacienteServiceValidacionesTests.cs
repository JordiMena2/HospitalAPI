using HospitalAPI.Application.DTOs.Pacientes;
using HospitalAPI.Application.Exceptions;
using HospitalAPI.Application.Interfaces;
using HospitalAPI.Application.Services;
using HospitalAPI.Domain.Entities;
using HospitalAPI.Domain.Enums;
using Moq;

namespace HospitalAPI.UnitTests.Services;

public class PacienteServiceValidacionesTests
{
    private readonly Mock<IPacienteRepository> _repositorio = new();
    private readonly PacienteService _servicio;

    public PacienteServiceValidacionesTests()
    {
        _servicio = new PacienteService(_repositorio.Object);
    }

    private static CrearPacienteDto DtoValido() => new(
        "Juan", "Perez", "00112345678", new DateOnly(1990, 5, 20), Sexo.Masculino, null, null, null);

    private static CrearPacienteDto ConCampo(string campo, string valor) => campo switch
    {
        "apellido" => DtoValido() with { Apellido = valor },
        "telefono" => DtoValido() with { Telefono = valor },
        "email" => DtoValido() with { Email = valor },
        "direccion" => DtoValido() with { Direccion = valor },
        _ => throw new ArgumentException($"Campo desconocido: {campo}")
    };

    private Paciente? CapturarPacienteGuardado()
    {
        Paciente? guardado = null;
        _repositorio
            .Setup(r => r.AgregarAsync(It.IsAny<Paciente>(), It.IsAny<CancellationToken>()))
            .Callback<Paciente, CancellationToken>((p, _) => guardado = p)
            .Returns(Task.CompletedTask);
        return guardado;
    }

    // ---------- Longitudes ----------

    [Fact]
    public async Task Crear_ConNombreDeMasDe100Caracteres_LanzaValidacion()
    {
        var dto = DtoValido() with { Nombre = new string('a', 101) };

        var ex = await Assert.ThrowsAsync<ValidacionException>(() => _servicio.CrearAsync(dto));

        Assert.Contains("100", ex.Message);
    }

    [Theory]
    [InlineData("apellido", 101)]
    [InlineData("telefono", 21)]
    [InlineData("email", 151)]
    [InlineData("direccion", 251)]
    public async Task Crear_ConCampoMasLargoQueElMaximo_LanzaValidacion(string campo, int cantidad)
    {
        var dto = ConCampo(campo, new string('a', cantidad));

        await Assert.ThrowsAsync<ValidacionException>(() => _servicio.CrearAsync(dto));

        _repositorio.Verify(
            r => r.AgregarAsync(It.IsAny<Paciente>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task Crear_ConNombreDeExactamente100Caracteres_EsValido()
    {
        var dto = DtoValido() with { Nombre = new string('a', 100) };

        var resultado = await _servicio.CrearAsync(dto);

        Assert.Equal(100, resultado.Nombre.Length);
    }

    // ---------- Correo electrónico ----------

    [Theory]
    [InlineData("no-es-correo")]
    [InlineData("juan@")]
    [InlineData("@example.com")]
    [InlineData("Juan <juan@example.com>")]
    public async Task Crear_ConCorreoInvalido_LanzaValidacion(string email)
    {
        var dto = DtoValido() with { Email = email };

        await Assert.ThrowsAsync<ValidacionException>(() => _servicio.CrearAsync(dto));
    }

    [Fact]
    public async Task Crear_ConCorreoValido_LoGuarda()
    {
        var dto = DtoValido() with { Email = "  juan@example.com  " };

        var resultado = await _servicio.CrearAsync(dto);

        Assert.Equal("juan@example.com", resultado.Email);
    }

    [Fact]
    public async Task Actualizar_ConCorreoInvalido_LanzaValidacionYNoGuarda()
    {
        var dto = new ActualizarPacienteDto(
            "Juan", "Perez", new DateOnly(1990, 5, 20), Sexo.Masculino, null, "no-es-correo", null);

        await Assert.ThrowsAsync<ValidacionException>(() => _servicio.ActualizarAsync(1, dto));

        _repositorio.Verify(r => r.GuardarCambiosAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    // ---------- Campos opcionales vacíos ----------

    [Fact]
    public async Task Crear_ConOpcionalesVaciosOSoloEspacios_LosGuardaComoNulos()
    {
        var dto = DtoValido() with { Telefono = "   ", Email = "", Direccion = " " };

        var resultado = await _servicio.CrearAsync(dto);

        Assert.Null(resultado.Telefono);
        Assert.Null(resultado.Email);
        Assert.Null(resultado.Direccion);
    }
}