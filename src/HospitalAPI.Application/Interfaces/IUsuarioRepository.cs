using HospitalAPI.Domain.Entities;

namespace HospitalAPI.Application.Interfaces;

public interface IUsuarioRepository
{
    Task<List<Usuario>> ListarAsync(bool soloActivos, CancellationToken ct = default);
    Task<Usuario?> ObtenerPorIdAsync(int id, CancellationToken ct = default);
    Task<Usuario?> ObtenerPorEmailAsync(string email, CancellationToken ct = default);
    Task<bool> ExisteEmailAsync(string email, CancellationToken ct = default);
    Task AgregarAsync(Usuario usuario, CancellationToken ct = default);
    Task GuardarCambiosAsync(CancellationToken ct = default);
}