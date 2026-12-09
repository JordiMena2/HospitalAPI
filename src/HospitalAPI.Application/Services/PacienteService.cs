using HospitalAPI.Application.DTOs.Pacientes;
using HospitalAPI.Application.Exceptions;
using HospitalAPI.Application.Interfaces;
using HospitalAPI.Domain.Entities;
using HospitalAPI.Domain.Enums;

namespace HospitalAPI.Application.Services;

public class PacienteService : IPacienteService
{
    private readonly IPacienteRepository _repositorio;

    public PacienteService(IPacienteRepository repositorio)
    {
        _repositorio = repositorio;
    }

    public async Task<List<PacienteDto>> ListarAsync(bool soloActivos, CancellationToken ct = default)
    {
        var pacientes = await _repositorio.ListarAsync(soloActivos, ct);
        return pacientes.Select(ADto).ToList();
    }

    public async Task<PacienteDto> ObtenerPorIdAsync(int id, CancellationToken ct = default)
    {
        var paciente = await ObtenerOFallarAsync(id, ct);
        return ADto(paciente);
    }

    public async Task<PacienteDto> CrearAsync(CrearPacienteDto dto, CancellationToken ct = default)
    {
        ValidarDatos(dto.Nombre, dto.Apellido, dto.FechaNacimiento, dto.Sexo);
        var cedula = NormalizarCedula(dto.Cedula);

        if (await _repositorio.ExisteCedulaAsync(cedula, ct))
        {
            throw new ConflictoException("Ya existe un paciente con esa cédula.");
        }

        var paciente = new Paciente
        {
            Nombre = dto.Nombre.Trim(),
            Apellido = dto.Apellido.Trim(),
            Cedula = cedula,
            FechaNacimiento = dto.FechaNacimiento,
            Sexo = dto.Sexo,
            Telefono = dto.Telefono?.Trim(),
            Email = dto.Email?.Trim(),
            Direccion = dto.Direccion?.Trim()
        };

        await _repositorio.AgregarAsync(paciente, ct);
        await _repositorio.GuardarCambiosAsync(ct);

        return ADto(paciente);
    }

    public async Task<PacienteDto> ActualizarAsync(int id, ActualizarPacienteDto dto, CancellationToken ct = default)
    {
        ValidarDatos(dto.Nombre, dto.Apellido, dto.FechaNacimiento, dto.Sexo);

        var paciente = await ObtenerOFallarAsync(id, ct);

        paciente.Nombre = dto.Nombre.Trim();
        paciente.Apellido = dto.Apellido.Trim();
        paciente.FechaNacimiento = dto.FechaNacimiento;
        paciente.Sexo = dto.Sexo;
        paciente.Telefono = dto.Telefono?.Trim();
        paciente.Email = dto.Email?.Trim();
        paciente.Direccion = dto.Direccion?.Trim();

        await _repositorio.GuardarCambiosAsync(ct);

        return ADto(paciente);
    }

    public async Task DesactivarAsync(int id, CancellationToken ct = default)
    {
        var paciente = await ObtenerOFallarAsync(id, ct);

        paciente.Activo = false;

        await _repositorio.GuardarCambiosAsync(ct);
    }

    private async Task<Paciente> ObtenerOFallarAsync(int id, CancellationToken ct)
    {
        var paciente = await _repositorio.ObtenerPorIdAsync(id, ct);

        return paciente
            ?? throw new RecursoNoEncontradoException($"No existe un paciente con id {id}.");
    }

    private static void ValidarDatos(string nombre, string apellido, DateOnly fechaNacimiento, Sexo sexo)
    {
        if (string.IsNullOrWhiteSpace(nombre))
        {
            throw new ValidacionException("El nombre es obligatorio.");
        }

        if (string.IsNullOrWhiteSpace(apellido))
        {
            throw new ValidacionException("El apellido es obligatorio.");
        }

        if (fechaNacimiento > DateOnly.FromDateTime(DateTime.UtcNow))
        {
            throw new ValidacionException("La fecha de nacimiento no puede estar en el futuro.");
        }

        if (!Enum.IsDefined(sexo))
        {
            throw new ValidacionException("El sexo indicado no es válido.");
        }
    }

    private static string NormalizarCedula(string cedula)
    {
        var limpia = (cedula ?? string.Empty).Replace("-", "").Replace(" ", "");

        if (limpia.Length != 11 || !limpia.All(char.IsDigit))
        {
            throw new ValidacionException("La cédula debe tener 11 dígitos.");
        }

        return limpia;
    }

    private static PacienteDto ADto(Paciente p) => new(
        p.Id,
        p.Nombre,
        p.Apellido,
        p.Cedula,
        p.FechaNacimiento,
        p.Sexo,
        p.Telefono,
        p.Email,
        p.Direccion,
        p.FechaRegistro,
        p.Activo);
}