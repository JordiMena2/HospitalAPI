using HospitalAPI.Application.DTOs.Especialidades;
using HospitalAPI.Application.Exceptions;
using HospitalAPI.Application.Interfaces;
using HospitalAPI.Application.Services;
using HospitalAPI.Domain.Entities;
using Moq;

namespace HospitalAPI.UnitTests.Services;

public class EspecialidadServiceTests
{
    private readonly Mock<IEspecialidadRepository> _repositorio = new();
    private readonly Mock<IMedicoRepository> _medicos = new();
    private readonly EspecialidadService _servicio;

    public EspecialidadServiceTests()
    {
        _servicio = new EspecialidadService(_repositorio.Object, _medicos.Object);
    }

    private static Especialidad EspecialidadExistente() => new()
    {
        Id = 1,
        Nombre = "Cardiologia",
        Descripcion = "Corazon y sistema circulatorio",
        Activo = true
    };

    private void EspecialidadNoExiste(int id)
    {
        _repositorio
            .Setup(r => r.ObtenerPorIdAsync(id, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Especialidad?)null);
    }

    private void NombreOcupado()
    {
        _repositorio
            .Setup(r => r.ExisteNombreAsync(It.IsAny<string>(), It.IsAny<int?>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
    }

    // ---------- Listar ----------

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task Listar_PasaElFiltroAlRepositorioYMapeaADto(bool soloActivos)
    {
        _repositorio
            .Setup(r => r.ListarAsync(soloActivos, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Especialidad> { EspecialidadExistente() });

        var resultado = await _servicio.ListarAsync(soloActivos);

        var dto = Assert.Single(resultado);
        Assert.Equal(1, dto.Id);
        Assert.Equal("Cardiologia", dto.Nombre);
        Assert.True(dto.Activo);
        _repositorio.Verify(r => r.ListarAsync(soloActivos, It.IsAny<CancellationToken>()), Times.Once);
    }

    // ---------- Obtener ----------

    [Fact]
    public async Task ObtenerPorId_Existente_DevuelveDto()
    {
        _repositorio
            .Setup(r => r.ObtenerPorIdAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(EspecialidadExistente());

        var resultado = await _servicio.ObtenerPorIdAsync(1);

        Assert.Equal(1, resultado.Id);
        Assert.Equal("Cardiologia", resultado.Nombre);
        Assert.Equal("Corazon y sistema circulatorio", resultado.Descripcion);
    }

    [Fact]
    public async Task ObtenerPorId_Inexistente_LanzaNoEncontrado()
    {
        EspecialidadNoExiste(99);

        await Assert.ThrowsAsync<RecursoNoEncontradoException>(() => _servicio.ObtenerPorIdAsync(99));
    }

    // ---------- Crear ----------

    [Fact]
    public async Task Crear_ConDatosValidos_RecortaEspaciosYGuarda()
    {
        Especialidad? guardada = null;
        _repositorio
            .Setup(r => r.AgregarAsync(It.IsAny<Especialidad>(), It.IsAny<CancellationToken>()))
            .Callback<Especialidad, CancellationToken>((e, _) => guardada = e)
            .Returns(Task.CompletedTask);

        var resultado = await _servicio.CrearAsync(
            new CrearEspecialidadDto("  Pediatria  ", "  Salud infantil  "));

        Assert.NotNull(guardada);
        Assert.Equal("Pediatria", guardada!.Nombre);
        Assert.Equal("Salud infantil", guardada.Descripcion);
        Assert.Equal("Pediatria", resultado.Nombre);
        Assert.True(resultado.Activo);
        _repositorio.Verify(r => r.GuardarCambiosAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public async Task Crear_ConDescripcionVacia_GuardaNull(string? descripcion)
    {
        var resultado = await _servicio.CrearAsync(new CrearEspecialidadDto("Neurologia", descripcion));

        Assert.Null(resultado.Descripcion);
    }

    [Fact]
    public async Task Crear_ConNombreDuplicado_LanzaConflictoYNoGuarda()
    {
        NombreOcupado();

        await Assert.ThrowsAsync<ConflictoException>(
            () => _servicio.CrearAsync(new CrearEspecialidadDto("Cardiologia", null)));

        _repositorio.Verify(
            r => r.AgregarAsync(It.IsAny<Especialidad>(), It.IsAny<CancellationToken>()),
            Times.Never);
        _repositorio.Verify(r => r.GuardarCambiosAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task Crear_ConNombreVacio_LanzaValidacionYNoGuarda(string nombre)
    {
        await Assert.ThrowsAsync<ValidacionException>(
            () => _servicio.CrearAsync(new CrearEspecialidadDto(nombre, null)));

        _repositorio.Verify(r => r.GuardarCambiosAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Crear_ConNombreDeMasDe100Caracteres_LanzaValidacion()
    {
        var nombre = new string('a', 101);

        await Assert.ThrowsAsync<ValidacionException>(
            () => _servicio.CrearAsync(new CrearEspecialidadDto(nombre, null)));
    }

    [Fact]
    public async Task Crear_ConNombreDeExactamente100Caracteres_EsValido()
    {
        var nombre = new string('a', 100);

        var resultado = await _servicio.CrearAsync(new CrearEspecialidadDto(nombre, null));

        Assert.Equal(nombre, resultado.Nombre);
    }

    [Fact]
    public async Task Crear_ConDescripcionDeMasDe250Caracteres_LanzaValidacion()
    {
        var descripcion = new string('d', 251);

        await Assert.ThrowsAsync<ValidacionException>(
            () => _servicio.CrearAsync(new CrearEspecialidadDto("Neurologia", descripcion)));
    }

    // ---------- Actualizar ----------

    [Fact]
    public async Task Actualizar_ConDatosValidos_ModificaYGuarda()
    {
        var existente = EspecialidadExistente();
        _repositorio
            .Setup(r => r.ObtenerPorIdAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existente);

        var resultado = await _servicio.ActualizarAsync(
            1, new ActualizarEspecialidadDto("  Cardiologia Clinica ", " Nueva descripcion "));

        Assert.Equal("Cardiologia Clinica", existente.Nombre);
        Assert.Equal("Nueva descripcion", existente.Descripcion);
        Assert.Equal("Cardiologia Clinica", resultado.Nombre);
        _repositorio.Verify(r => r.GuardarCambiosAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Actualizar_ComparaElNombreExcluyendoElPropioId()
    {
        _repositorio
            .Setup(r => r.ObtenerPorIdAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(EspecialidadExistente());

        await _servicio.ActualizarAsync(1, new ActualizarEspecialidadDto("Cardiologia", null));

        _repositorio.Verify(
            r => r.ExisteNombreAsync("Cardiologia", 1, It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task Actualizar_Inexistente_LanzaNoEncontradoYNoGuarda()
    {
        EspecialidadNoExiste(99);

        await Assert.ThrowsAsync<RecursoNoEncontradoException>(
            () => _servicio.ActualizarAsync(99, new ActualizarEspecialidadDto("Neurologia", null)));

        _repositorio.Verify(r => r.GuardarCambiosAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Actualizar_ConNombreDeOtraEspecialidad_LanzaConflictoYNoGuarda()
    {
        var existente = EspecialidadExistente();
        _repositorio
            .Setup(r => r.ObtenerPorIdAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existente);
        NombreOcupado();

        await Assert.ThrowsAsync<ConflictoException>(
            () => _servicio.ActualizarAsync(1, new ActualizarEspecialidadDto("Pediatria", null)));

        Assert.Equal("Cardiologia", existente.Nombre);
        _repositorio.Verify(r => r.GuardarCambiosAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Actualizar_ConNombreVacio_LanzaValidacion()
    {
        await Assert.ThrowsAsync<ValidacionException>(
            () => _servicio.ActualizarAsync(1, new ActualizarEspecialidadDto("  ", null)));
    }

    // ---------- Desactivar ----------

    [Fact]
    public async Task Desactivar_Existente_MarcaInactivaYGuarda()
    {
        var existente = EspecialidadExistente();
        _repositorio
            .Setup(r => r.ObtenerPorIdAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existente);

        await _servicio.DesactivarAsync(1);

        Assert.False(existente.Activo);
        _repositorio.Verify(r => r.GuardarCambiosAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Desactivar_Inexistente_LanzaNoEncontradoYNoGuarda()
    {
        EspecialidadNoExiste(99);

        await Assert.ThrowsAsync<RecursoNoEncontradoException>(() => _servicio.DesactivarAsync(99));

        _repositorio.Verify(r => r.GuardarCambiosAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

        [Fact]
    public async Task Desactivar_ConMedicosActivos_LanzaConflictoYNoGuarda()
    {
        var existente = EspecialidadExistente();
        _repositorio
            .Setup(r => r.ObtenerPorIdAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existente);
        _medicos
            .Setup(r => r.ExistenActivosConEspecialidadAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        await Assert.ThrowsAsync<ConflictoException>(() => _servicio.DesactivarAsync(1));

        Assert.True(existente.Activo);
        _repositorio.Verify(r => r.GuardarCambiosAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Desactivar_SinMedicosActivos_ConsultaPorEsaEspecialidadYLaDesactiva()
    {
        var existente = EspecialidadExistente();
        _repositorio
            .Setup(r => r.ObtenerPorIdAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existente);
        _medicos
            .Setup(r => r.ExistenActivosConEspecialidadAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        await _servicio.DesactivarAsync(1);

        Assert.False(existente.Activo);
        _medicos.Verify(
            r => r.ExistenActivosConEspecialidadAsync(1, It.IsAny<CancellationToken>()),
            Times.Once);
        _repositorio.Verify(r => r.GuardarCambiosAsync(It.IsAny<CancellationToken>()), Times.Once);
    }
}