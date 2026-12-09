using HospitalAPI.Application.DTOs.Pacientes;

namespace HospitalAPI.Application.Interfaces;

public interface IPacienteService
{
    Task<List<PacienteDto>> ListarAsync(bool soloActivos, CancellationToken ct = default);
    Task<PacienteDto> ObtenerPorIdAsync(int id, CancellationToken ct = default);
    Task<PacienteDto> CrearAsync(CrearPacienteDto dto, CancellationToken ct = default);
    Task<PacienteDto> ActualizarAsync(int id, ActualizarPacienteDto dto, CancellationToken ct = default);
    Task DesactivarAsync(int id, CancellationToken ct = default);
}