using HospitalAPI.Domain.Entities;

namespace HospitalAPI.Application.Interfaces;

public interface IPacienteRepository
{
    Task<List<Paciente>> ListarAsync(bool soloActivos, CancellationToken ct = default);
    Task<Paciente?> ObtenerPorIdAsync(int id, CancellationToken ct = default);
    Task<bool> ExisteCedulaAsync(string cedula, CancellationToken ct = default);
    Task AgregarAsync(Paciente paciente, CancellationToken ct = default);
    Task GuardarCambiosAsync(CancellationToken ct = default);
}