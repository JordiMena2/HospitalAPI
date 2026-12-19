using HospitalAPI.Application.Interfaces;
using HospitalAPI.Domain.Entities;
using HospitalAPI.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace HospitalAPI.Infrastructure.Repositories;

public class UsuarioRepository : IUsuarioRepository
{
    private readonly HospitalDbContext _context;

    public UsuarioRepository(HospitalDbContext context)
    {
        _context = context;
    }

    public Task<List<Usuario>> ListarAsync(bool soloActivos, CancellationToken ct = default)
    {
        var consulta = _context.Usuarios.AsNoTracking();

        if (soloActivos)
        {
            consulta = consulta.Where(u => u.Activo);
        }

        return consulta
            .OrderBy(u => u.NombreCompleto)
            .ToListAsync(ct);
    }

    public Task<Usuario?> ObtenerPorIdAsync(int id, CancellationToken ct = default)
    {
        return _context.Usuarios.FirstOrDefaultAsync(u => u.Id == id, ct);
    }

    public Task<Usuario?> ObtenerPorEmailAsync(string email, CancellationToken ct = default)
    {
        return _context.Usuarios.FirstOrDefaultAsync(u => u.Email == email, ct);
    }

    public Task<bool> ExisteEmailAsync(string email, CancellationToken ct = default)
    {
        return _context.Usuarios.AnyAsync(u => u.Email == email, ct);
    }

    public async Task AgregarAsync(Usuario usuario, CancellationToken ct = default)
    {
        await _context.Usuarios.AddAsync(usuario, ct);
    }

    public Task GuardarCambiosAsync(CancellationToken ct = default)
    {
        return _context.SaveChangesAsync(ct);
    }
}