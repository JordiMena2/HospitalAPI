using HospitalAPI.Application.Interfaces;
using HospitalAPI.Domain.Entities;
using HospitalAPI.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace HospitalAPI.Infrastructure.Repositories;

public class PacienteRepository : IPacienteRepository
{
    private readonly HospitalDbContext _context;

    public PacienteRepository(HospitalDbContext context)
    {
        _context = context;
    }

    public Task<List<Paciente>> ListarAsync(bool soloActivos, CancellationToken ct = default)
    {
        var consulta = _context.Pacientes.AsNoTracking();

        if (soloActivos)
        {
            consulta = consulta.Where(p => p.Activo);
        }

        return consulta
            .OrderBy(p => p.Apellido)
            .ThenBy(p => p.Nombre)
            .ToListAsync(ct);
    }

    public Task<Paciente?> ObtenerPorIdAsync(int id, CancellationToken ct = default)
    {
        return _context.Pacientes.FirstOrDefaultAsync(p => p.Id == id, ct);
    }

    public Task<bool> ExisteCedulaAsync(string cedula, CancellationToken ct = default)
    {
        return _context.Pacientes.AnyAsync(p => p.Cedula == cedula, ct);
    }

    public async Task AgregarAsync(Paciente paciente, CancellationToken ct = default)
    {
        await _context.Pacientes.AddAsync(paciente, ct);
    }

    public Task GuardarCambiosAsync(CancellationToken ct = default)
    {
        return _context.SaveChangesAsync(ct);
    }
}