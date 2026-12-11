using HospitalAPI.Application.DTOs.Medicos;
using HospitalAPI.Application.Exceptions;
using HospitalAPI.Application.Interfaces;
using HospitalAPI.Application.Services;
using HospitalAPI.Domain.Entities;
using Moq;

namespace HospitalAPI.UnitTests.Services;

public class MedicoServiceTests
{
    private readonly Mock<IMedicoRepository> _medicos = new();
    private readonly Mock<IEspecialidadRepository> _especialidades = new();
    private readonly MedicoService _servicio;

    public MedicoServiceTests()
    {
        _servicio = new MedicoService(_medicos.Object, _especialidades.Object);
    }

    // ---------- Ayudantes ----------

    private static Especialidad EspecialidadActiva(int id = 1, string nombre = "Cardiologia") => new()
    {
        Id = id,
        Nombre = nombre,
        Activo = true
    };

    private void EspecialidadDisponible(Especialidad especialidad)
    {
        _especialidades
            .Setup(r => r.ObtenerPorIdAsync(especialidad.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(especialidad);
    }

    private void EspecialidadNoExiste(int id)
    {
        _especialidades
            .Setup(r => r.ObtenerPorIdAsync(id, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Especialidad?)null);
    }

    private static Medico MedicoExistente() => new()
    {
        Id = 1,
        Nombre = "Laura",
        Apellido = "Gomez",
        Cedula = "00100000011",
        Exequatur = "EX-1001",
        Telefono = "8095551234",
        Email = "laura@example.com",
        EspecialidadId = 1,
        Especialidad = EspecialidadActiva(),
        Activo = true
    };

    private void MedicoDisponible(Medico medico)
    {
        _medicos
            .Setup(r => r.ObtenerPorIdAsync(medico.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(medico);
    }

    private void MedicoNoExiste(int id)
    {
        _medicos
            .Setup(r => r.ObtenerPorIdAsync(id, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Medico?)null);
    }

    private static CrearMedicoDto DtoValido(string cedula = "00100000011") => new(
        "Laura", "Gomez", cedula, "EX-1001", null, null, 1);

    private static CrearMedicoDto ConCampo(string campo, string valor) => campo switch
    {
        "nombre" => DtoValido() with { Nombre = valor },
        "apellido" => DtoValido() with { Apellido = valor },
        "exequatur" => DtoValido() with { Exequatur = valor },
        "telefono" => DtoValido() with { Telefono = valor },
        "email" => DtoValido() with { Email = valor },
        _ => throw new ArgumentException($"Campo desconocido: {campo}")
    };

    // ---------- Listar ----------

    [Fact]
    public async Task Listar_PasaLosFiltrosAlRepositorioYMapeaLaEspecialidad()
    {
        _medicos
            .Setup(r => r.ListarAsync(false, 1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Medico> { MedicoExistente() });

        var resultado = await _servicio.ListarAsync(false, 1);

        var dto = Assert.Single(resultado);
        Assert.Equal("Laura", dto.Nombre);
        Assert.Equal("Cardiologia", dto.Especialidad);
        _medicos.Verify(r => r.ListarAsync(false, 1, It.IsAny<CancellationToken>()), Times.Once);
    }

    // ---------- Obtener ----------

    [Fact]
    public async Task ObtenerPorId_Existente_DevuelveDtoConEspecialidad()
    {
        MedicoDisponible(MedicoExistente());

        var resultado = await _servicio.ObtenerPorIdAsync(1);

        Assert.Equal(1, resultado.Id);
        Assert.Equal("EX-1001", resultado.Exequatur);
        Assert.Equal("Cardiologia", resultado.Especialidad);
    }

    [Fact]
    public async Task ObtenerPorId_Inexistente_LanzaNoEncontrado()
    {
        MedicoNoExiste(99);

        await Assert.ThrowsAsync<RecursoNoEncontradoException>(() => _servicio.ObtenerPorIdAsync(99));
    }

    // ---------- Crear: caso feliz ----------

    [Fact]
    public async Task Crear_ConDatosValidos_NormalizaCedulaYGuardaConSuEspecialidad()
    {
        Medico? guardado = null;
        EspecialidadDisponible(EspecialidadActiva());
        _medicos
            .Setup(r => r.AgregarAsync(It.IsAny<Medico>(), It.IsAny<CancellationToken>()))
            .Callback<Medico, CancellationToken>((m, _) => guardado = m)
            .Returns(Task.CompletedTask);

        var resultado = await _servicio.CrearAsync(DtoValido("001-0000001-1"));

        Assert.NotNull(guardado);
        Assert.Equal("00100000011", guardado!.Cedula);
        Assert.Equal(1, guardado.EspecialidadId);
        Assert.Equal("Cardiologia", resultado.Especialidad);
        Assert.True(resultado.Activo);
        _medicos.Verify(r => r.GuardarCambiosAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    // ---------- Crear: especialidad ----------

    [Fact]
    public async Task Crear_ConEspecialidadInexistente_LanzaValidacionYNoGuarda()
    {
        EspecialidadNoExiste(1);

        await Assert.ThrowsAsync<ValidacionException>(() => _servicio.CrearAsync(DtoValido()));

        _medicos.Verify(
            r => r.AgregarAsync(It.IsAny<Medico>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task Crear_ConEspecialidadInactiva_LanzaValidacionYNoGuarda()
    {
        EspecialidadDisponible(new Especialidad { Id = 1, Nombre = "Cardiologia", Activo = false });

        await Assert.ThrowsAsync<ValidacionException>(() => _servicio.CrearAsync(DtoValido()));

        _medicos.Verify(r => r.GuardarCambiosAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    // ---------- Crear: duplicados ----------

    [Fact]
    public async Task Crear_ConCedulaDuplicada_LanzaConflictoYNoGuarda()
    {
        EspecialidadDisponible(EspecialidadActiva());
        _medicos
            .Setup(r => r.ExisteCedulaAsync("00100000011", It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        await Assert.ThrowsAsync<ConflictoException>(() => _servicio.CrearAsync(DtoValido()));

        _medicos.Verify(r => r.GuardarCambiosAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Crear_ConExequaturDuplicado_LanzaConflictoYNoGuarda()
    {
        EspecialidadDisponible(EspecialidadActiva());
        _medicos
            .Setup(r => r.ExisteExequaturAsync(It.IsAny<string>(), It.IsAny<int?>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        await Assert.ThrowsAsync<ConflictoException>(() => _servicio.CrearAsync(DtoValido()));

        _medicos.Verify(r => r.GuardarCambiosAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    // ---------- Crear: validaciones ----------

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
    [InlineData("nombre", "")]
    [InlineData("nombre", "   ")]
    [InlineData("apellido", "")]
    [InlineData("exequatur", "   ")]
    public async Task Crear_ConCampoObligatorioVacio_LanzaValidacion(string campo, string valor)
    {
        await Assert.ThrowsAsync<ValidacionException>(() => _servicio.CrearAsync(ConCampo(campo, valor)));
    }

    [Theory]
    [InlineData("nombre", 101)]
    [InlineData("apellido", 101)]
    [InlineData("exequatur", 21)]
    [InlineData("telefono", 21)]
    [InlineData("email", 151)]
    public async Task Crear_ConCampoMasLargoQueElMaximo_LanzaValidacion(string campo, int cantidad)
    {
        var dto = ConCampo(campo, new string('a', cantidad));

        await Assert.ThrowsAsync<ValidacionException>(() => _servicio.CrearAsync(dto));

        _medicos.Verify(
            r => r.AgregarAsync(It.IsAny<Medico>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Theory]
    [InlineData("no-es-correo")]
    [InlineData("laura@")]
    [InlineData("@example.com")]
    [InlineData("Laura <laura@example.com>")]
    public async Task Crear_ConCorreoInvalido_LanzaValidacion(string email)
    {
        await Assert.ThrowsAsync<ValidacionException>(
            () => _servicio.CrearAsync(DtoValido() with { Email = email }));
    }

    [Fact]
    public async Task Crear_ConCorreoValidoConEspacios_LoGuardaRecortado()
    {
        EspecialidadDisponible(EspecialidadActiva());

        var resultado = await _servicio.CrearAsync(DtoValido() with { Email = "  laura@example.com  " });

        Assert.Equal("laura@example.com", resultado.Email);
    }

    [Fact]
    public async Task Crear_ConOpcionalesVaciosOSoloEspacios_LosGuardaComoNulos()
    {
        EspecialidadDisponible(EspecialidadActiva());

        var resultado = await _servicio.CrearAsync(DtoValido() with { Telefono = "   ", Email = "" });

        Assert.Null(resultado.Telefono);
        Assert.Null(resultado.Email);
    }

    // ---------- Actualizar ----------

    [Fact]
    public async Task Actualizar_ConLaMismaEspecialidad_NoLaVuelveAConsultar()
    {
        var existente = MedicoExistente();
        MedicoDisponible(existente);
        var dto = new ActualizarMedicoDto("Laura", "Gomez Perez", "EX-1001", null, null, 1);

        var resultado = await _servicio.ActualizarAsync(1, dto);

        Assert.Equal("Gomez Perez", existente.Apellido);
        Assert.Equal("Gomez Perez", resultado.Apellido);
        Assert.Equal("00100000011", resultado.Cedula);
        _especialidades.Verify(
            r => r.ObtenerPorIdAsync(It.IsAny<int>(), It.IsAny<CancellationToken>()),
            Times.Never);
        _medicos.Verify(r => r.GuardarCambiosAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Actualizar_ComparaElExequaturExcluyendoElPropioId()
    {
        MedicoDisponible(MedicoExistente());

        await _servicio.ActualizarAsync(1, new ActualizarMedicoDto("Laura", "Gomez", "EX-1001", null, null, 1));

        _medicos.Verify(
            r => r.ExisteExequaturAsync("EX-1001", 1, It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task Actualizar_ConEspecialidadNuevaActiva_LaAsigna()
    {
        var existente = MedicoExistente();
        MedicoDisponible(existente);
        EspecialidadDisponible(EspecialidadActiva(2, "Pediatria"));

        var resultado = await _servicio.ActualizarAsync(
            1, new ActualizarMedicoDto("Laura", "Gomez", "EX-1001", null, null, 2));

        Assert.Equal(2, existente.EspecialidadId);
        Assert.Equal(2, resultado.EspecialidadId);
        Assert.Equal("Pediatria", resultado.Especialidad);
    }

    [Fact]
    public async Task Actualizar_ConEspecialidadNuevaInactiva_LanzaValidacionYNoGuarda()
    {
        var existente = MedicoExistente();
        MedicoDisponible(existente);
        EspecialidadDisponible(new Especialidad { Id = 2, Nombre = "Pediatria", Activo = false });

        await Assert.ThrowsAsync<ValidacionException>(
            () => _servicio.ActualizarAsync(1, new ActualizarMedicoDto("Laura", "Gomez", "EX-1001", null, null, 2)));

        Assert.Equal(1, existente.EspecialidadId);
        _medicos.Verify(r => r.GuardarCambiosAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Actualizar_ConExequaturDeOtroMedico_LanzaConflictoYNoGuarda()
    {
        MedicoDisponible(MedicoExistente());
        _medicos
            .Setup(r => r.ExisteExequaturAsync("EX-9999", 1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        await Assert.ThrowsAsync<ConflictoException>(
            () => _servicio.ActualizarAsync(1, new ActualizarMedicoDto("Laura", "Gomez", "EX-9999", null, null, 1)));

        _medicos.Verify(r => r.GuardarCambiosAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Actualizar_Inexistente_LanzaNoEncontradoYNoGuarda()
    {
        MedicoNoExiste(99);

        await Assert.ThrowsAsync<RecursoNoEncontradoException>(
            () => _servicio.ActualizarAsync(99, new ActualizarMedicoDto("Ana", "Ruiz", "EX-5", null, null, 1)));

        _medicos.Verify(r => r.GuardarCambiosAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Actualizar_ConNombreVacio_LanzaValidacion()
    {
        await Assert.ThrowsAsync<ValidacionException>(
            () => _servicio.ActualizarAsync(1, new ActualizarMedicoDto("  ", "Gomez", "EX-1001", null, null, 1)));
    }

    // ---------- Desactivar ----------

    [Fact]
    public async Task Desactivar_Existente_MarcaInactivoYGuarda()
    {
        var existente = MedicoExistente();
        MedicoDisponible(existente);

        await _servicio.DesactivarAsync(1);

        Assert.False(existente.Activo);
        _medicos.Verify(r => r.GuardarCambiosAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Desactivar_Inexistente_LanzaNoEncontradoYNoGuarda()
    {
        MedicoNoExiste(99);

        await Assert.ThrowsAsync<RecursoNoEncontradoException>(() => _servicio.DesactivarAsync(99));

        _medicos.Verify(r => r.GuardarCambiosAsync(It.IsAny<CancellationToken>()), Times.Never);
    }
}