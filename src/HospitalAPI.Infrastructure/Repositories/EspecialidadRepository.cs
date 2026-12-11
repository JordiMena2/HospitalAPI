using HospitalAPI.Application.Interfaces;
using HospitalAPI.Domain.Entities;
using HospitalAPI.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace HospitalAPI.Infrastructure.Repositories;

public class EspecialidadRepository : IEspecialidadRepository
{
    private readonly HospitalDbContext _context;

    public EspecialidadRepository(HospitalDbContext context)
    {
        _context = context;
    }

    public Task<List<Especialidad>> ListarAsync(bool soloActivos, CancellationToken ct = default)
    {
        var consulta = _context.Especialidades.AsNoTracking();

        if (soloActivos)
        {
            consulta = consulta.Where(e => e.Activo);
        }

        return consulta
            .OrderBy(e => e.Nombre)
            .ToListAsync(ct);
    }

    public Task<Especialidad?> ObtenerPorIdAsync(int id, CancellationToken ct = default)
    {
        return _context.Especialidades.FirstOrDefaultAsync(e => e.Id == id, ct);
    }

    public Task<bool> ExisteNombreAsync(string nombre, int? excluirId = null, CancellationToken ct = default)
    {
        return _context.Especialidades.AnyAsync(
            e => e.Nombre == nombre && (excluirId == null || e.Id != excluirId),
            ct);
    }

    public async Task AgregarAsync(Especialidad especialidad, CancellationToken ct = default)
    {
        await _context.Especialidades.AddAsync(especialidad, ct);
    }

    public Task GuardarCambiosAsync(CancellationToken ct = default)
    {
        return _context.SaveChangesAsync(ct);
    }
}