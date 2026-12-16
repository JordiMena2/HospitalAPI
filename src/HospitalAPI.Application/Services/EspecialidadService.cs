using HospitalAPI.Application.DTOs.Especialidades;
using HospitalAPI.Application.Exceptions;
using HospitalAPI.Application.Interfaces;
using HospitalAPI.Domain.Entities;

namespace HospitalAPI.Application.Services;

public class EspecialidadService : IEspecialidadService
{
    private const int MaxNombre = 100;
    private const int MaxDescripcion = 250;

    private readonly IEspecialidadRepository _repositorio;
    private readonly IMedicoRepository _medicos;

    public EspecialidadService(IEspecialidadRepository repositorio, IMedicoRepository medicos)
    {
        _repositorio = repositorio;
        _medicos = medicos;
    }

    public async Task<List<EspecialidadDto>> ListarAsync(bool soloActivos, CancellationToken ct = default)
    {
        var especialidades = await _repositorio.ListarAsync(soloActivos, ct);
        return especialidades.Select(ADto).ToList();
    }

    public async Task<EspecialidadDto> ObtenerPorIdAsync(int id, CancellationToken ct = default)
    {
        var especialidad = await ObtenerOFallarAsync(id, ct);
        return ADto(especialidad);
    }

    public async Task<EspecialidadDto> CrearAsync(CrearEspecialidadDto dto, CancellationToken ct = default)
    {
        ValidarDatos(dto.Nombre, dto.Descripcion);
        var nombre = dto.Nombre.Trim();

        if (await _repositorio.ExisteNombreAsync(nombre, null, ct))
        {
            throw new ConflictoException("Ya existe una especialidad con ese nombre.");
        }

        var especialidad = new Especialidad
        {
            Nombre = nombre,
            Descripcion = Opcional(dto.Descripcion)
        };

        await _repositorio.AgregarAsync(especialidad, ct);
        await _repositorio.GuardarCambiosAsync(ct);

        return ADto(especialidad);
    }

    public async Task<EspecialidadDto> ActualizarAsync(int id, ActualizarEspecialidadDto dto, CancellationToken ct = default)
    {
        ValidarDatos(dto.Nombre, dto.Descripcion);
        var nombre = dto.Nombre.Trim();

        var especialidad = await ObtenerOFallarAsync(id, ct);

        if (await _repositorio.ExisteNombreAsync(nombre, id, ct))
        {
            throw new ConflictoException("Ya existe una especialidad con ese nombre.");
        }

        especialidad.Nombre = nombre;
        especialidad.Descripcion = Opcional(dto.Descripcion);

        await _repositorio.GuardarCambiosAsync(ct);

        return ADto(especialidad);
    }

    public async Task DesactivarAsync(int id, CancellationToken ct = default)
    {
        var especialidad = await ObtenerOFallarAsync(id, ct);

        if (await _medicos.ExistenActivosConEspecialidadAsync(id, ct))
        {
            throw new ConflictoException(
                "No se puede desactivar la especialidad porque tiene médicos activos asignados.");
        }

        especialidad.Activo = false;

        await _repositorio.GuardarCambiosAsync(ct);
    }

    private async Task<Especialidad> ObtenerOFallarAsync(int id, CancellationToken ct)
    {
        var especialidad = await _repositorio.ObtenerPorIdAsync(id, ct);

        return especialidad
            ?? throw new RecursoNoEncontradoException($"No existe una especialidad con id {id}.");
    }

    private static void ValidarDatos(string nombre, string? descripcion)
    {
        if (string.IsNullOrWhiteSpace(nombre))
        {
            throw new ValidacionException("El nombre es obligatorio.");
        }

        if (nombre.Trim().Length > MaxNombre)
        {
            throw new ValidacionException($"El nombre no puede superar {MaxNombre} caracteres.");
        }

        if (descripcion is not null && descripcion.Trim().Length > MaxDescripcion)
        {
            throw new ValidacionException($"La descripción no puede superar {MaxDescripcion} caracteres.");
        }
    }

    private static string? Opcional(string? valor)
    {
        return string.IsNullOrWhiteSpace(valor) ? null : valor.Trim();
    }

    private static EspecialidadDto ADto(Especialidad e) => new(
        e.Id,
        e.Nombre,
        e.Descripcion,
        e.Activo);
}