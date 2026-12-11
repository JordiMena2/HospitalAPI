using HospitalAPI.Application.DTOs.Especialidades;

namespace HospitalAPI.Application.Interfaces;

public interface IEspecialidadService
{
    Task<List<EspecialidadDto>> ListarAsync(bool soloActivos, CancellationToken ct = default);
    Task<EspecialidadDto> ObtenerPorIdAsync(int id, CancellationToken ct = default);
    Task<EspecialidadDto> CrearAsync(CrearEspecialidadDto dto, CancellationToken ct = default);
    Task<EspecialidadDto> ActualizarAsync(int id, ActualizarEspecialidadDto dto, CancellationToken ct = default);
    Task DesactivarAsync(int id, CancellationToken ct = default);
}