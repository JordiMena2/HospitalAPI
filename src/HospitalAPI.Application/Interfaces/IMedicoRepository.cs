using HospitalAPI.Domain.Entities;

namespace HospitalAPI.Application.Interfaces;

public interface IMedicoRepository
{
    Task<List<Medico>> ListarAsync(bool soloActivos, int? especialidadId, CancellationToken ct = default);
    Task<Medico?> ObtenerPorIdAsync(int id, CancellationToken ct = default);
    Task<bool> ExisteCedulaAsync(string cedula, CancellationToken ct = default);
    Task<bool> ExisteExequaturAsync(string exequatur, int? excluirId = null, CancellationToken ct = default);
    Task<bool> ExistenActivosConEspecialidadAsync(int especialidadId, CancellationToken ct = default);
    Task AgregarAsync(Medico medico, CancellationToken ct = default);
    Task GuardarCambiosAsync(CancellationToken ct = default);
}