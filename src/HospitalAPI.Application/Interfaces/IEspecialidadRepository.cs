using HospitalAPI.Domain.Entities;

namespace HospitalAPI.Application.Interfaces;

public interface IEspecialidadRepository
{
    Task<List<Especialidad>> ListarAsync(bool soloActivos, CancellationToken ct = default);
    Task<Especialidad?> ObtenerPorIdAsync(int id, CancellationToken ct = default);
    Task<bool> ExisteNombreAsync(string nombre, int? excluirId = null, CancellationToken ct = default);
    Task AgregarAsync(Especialidad especialidad, CancellationToken ct = default);
    Task GuardarCambiosAsync(CancellationToken ct = default);
}