using HospitalAPI.Application.DTOs.Medicos;

namespace HospitalAPI.Application.Interfaces;

public interface IMedicoService
{
    Task<List<MedicoDto>> ListarAsync(bool soloActivos, int? especialidadId, CancellationToken ct = default);
    Task<MedicoDto> ObtenerPorIdAsync(int id, CancellationToken ct = default);
    Task<MedicoDto> CrearAsync(CrearMedicoDto dto, CancellationToken ct = default);
    Task<MedicoDto> ActualizarAsync(int id, ActualizarMedicoDto dto, CancellationToken ct = default);
    Task DesactivarAsync(int id, CancellationToken ct = default);
}