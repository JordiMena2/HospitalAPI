using HospitalAPI.Application.Interfaces;
using HospitalAPI.Domain.Entities;
using HospitalAPI.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace HospitalAPI.Infrastructure.Repositories;

public class MedicoRepository : IMedicoRepository
{
    private readonly HospitalDbContext _context;

    public MedicoRepository(HospitalDbContext context)
    {
        _context = context;
    }

    public Task<List<Medico>> ListarAsync(bool soloActivos, int? especialidadId, CancellationToken ct = default)
    {
        IQueryable<Medico> consulta = _context.Medicos
            .AsNoTracking()
            .Include(m => m.Especialidad);

        if (soloActivos)
        {
            consulta = consulta.Where(m => m.Activo);
        }

        if (especialidadId.HasValue)
        {
            consulta = consulta.Where(m => m.EspecialidadId == especialidadId.Value);
        }

        return consulta
            .OrderBy(m => m.Apellido)
            .ThenBy(m => m.Nombre)
            .ToListAsync(ct);
    }

    public Task<Medico?> ObtenerPorIdAsync(int id, CancellationToken ct = default)
    {
        return _context.Medicos
            .Include(m => m.Especialidad)
            .FirstOrDefaultAsync(m => m.Id == id, ct);
    }

    public Task<bool> ExisteCedulaAsync(string cedula, CancellationToken ct = default)
    {
        return _context.Medicos.AnyAsync(m => m.Cedula == cedula, ct);
    }

    public Task<bool> ExisteExequaturAsync(string exequatur, int? excluirId = null, CancellationToken ct = default)
    {
        return _context.Medicos.AnyAsync(
            m => m.Exequatur == exequatur && (excluirId == null || m.Id != excluirId),
            ct);
    }

        public Task<bool> ExistenActivosConEspecialidadAsync(int especialidadId, CancellationToken ct = default)
    {
        return _context.Medicos.AnyAsync(
            m => m.EspecialidadId == especialidadId && m.Activo,
            ct);
    }

    public async Task AgregarAsync(Medico medico, CancellationToken ct = default)
    {
        await _context.Medicos.AddAsync(medico, ct);
    }

    public Task GuardarCambiosAsync(CancellationToken ct = default)
    {
        return _context.SaveChangesAsync(ct);
    }
}