using System.Net.Mail;
using HospitalAPI.Application.DTOs.Pacientes;
using HospitalAPI.Application.Exceptions;
using HospitalAPI.Application.Interfaces;
using HospitalAPI.Domain.Entities;
using HospitalAPI.Domain.Enums;

namespace HospitalAPI.Application.Services;

public class PacienteService : IPacienteService
{
    private const int MaxNombre = 100;
    private const int MaxApellido = 100;
    private const int MaxTelefono = 20;
    private const int MaxEmail = 150;
    private const int MaxDireccion = 250;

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
        ValidarDatos(dto.Nombre, dto.Apellido, dto.FechaNacimiento, dto.Sexo, dto.Telefono, dto.Email, dto.Direccion);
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
            Telefono = Opcional(dto.Telefono),
            Email = Opcional(dto.Email),
            Direccion = Opcional(dto.Direccion)
        };

        await _repositorio.AgregarAsync(paciente, ct);
        await _repositorio.GuardarCambiosAsync(ct);

        return ADto(paciente);
    }

    public async Task<PacienteDto> ActualizarAsync(int id, ActualizarPacienteDto dto, CancellationToken ct = default)
    {
        ValidarDatos(dto.Nombre, dto.Apellido, dto.FechaNacimiento, dto.Sexo, dto.Telefono, dto.Email, dto.Direccion);

        var paciente = await ObtenerOFallarAsync(id, ct);

        paciente.Nombre = dto.Nombre.Trim();
        paciente.Apellido = dto.Apellido.Trim();
        paciente.FechaNacimiento = dto.FechaNacimiento;
        paciente.Sexo = dto.Sexo;
        paciente.Telefono = Opcional(dto.Telefono);
        paciente.Email = Opcional(dto.Email);
        paciente.Direccion = Opcional(dto.Direccion);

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

    private static void ValidarDatos(
        string nombre,
        string apellido,
        DateOnly fechaNacimiento,
        Sexo sexo,
        string? telefono,
        string? email,
        string? direccion)
    {
        if (string.IsNullOrWhiteSpace(nombre))
        {
            throw new ValidacionException("El nombre es obligatorio.");
        }

        if (string.IsNullOrWhiteSpace(apellido))
        {
            throw new ValidacionException("El apellido es obligatorio.");
        }

        ValidarLongitud("El nombre", nombre, MaxNombre);
        ValidarLongitud("El apellido", apellido, MaxApellido);
        ValidarLongitud("El teléfono", telefono, MaxTelefono);
        ValidarLongitud("El correo electrónico", email, MaxEmail);
        ValidarLongitud("La dirección", direccion, MaxDireccion);

        ValidarEmail(email);

        if (fechaNacimiento > DateOnly.FromDateTime(DateTime.UtcNow))
        {
            throw new ValidacionException("La fecha de nacimiento no puede estar en el futuro.");
        }

        if (!Enum.IsDefined(sexo))
        {
            throw new ValidacionException("El sexo indicado no es válido.");
        }
    }

    private static void ValidarLongitud(string campo, string? valor, int maximo)
    {
        if (valor is not null && valor.Trim().Length > maximo)
        {
            throw new ValidacionException($"{campo} no puede superar {maximo} caracteres.");
        }
    }

    private static void ValidarEmail(string? email)
    {
        var limpio = email?.Trim();

        if (string.IsNullOrEmpty(limpio))
        {
            return;
        }

        if (!MailAddress.TryCreate(limpio, out var direccion) || direccion.Address != limpio)
        {
            throw new ValidacionException("El correo electrónico no tiene un formato válido.");
        }
    }

    private static string? Opcional(string? valor)
    {
        return string.IsNullOrWhiteSpace(valor) ? null : valor.Trim();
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