using System.Net.Mail;
using HospitalAPI.Application.DTOs.Medicos;
using HospitalAPI.Application.Exceptions;
using HospitalAPI.Application.Interfaces;
using HospitalAPI.Domain.Entities;

namespace HospitalAPI.Application.Services;

public class MedicoService : IMedicoService
{
    private const int MaxNombre = 100;
    private const int MaxApellido = 100;
    private const int MaxExequatur = 20;
    private const int MaxTelefono = 20;
    private const int MaxEmail = 150;

    private readonly IMedicoRepository _medicos;
    private readonly IEspecialidadRepository _especialidades;

    public MedicoService(IMedicoRepository medicos, IEspecialidadRepository especialidades)
    {
        _medicos = medicos;
        _especialidades = especialidades;
    }

    public async Task<List<MedicoDto>> ListarAsync(bool soloActivos, int? especialidadId, CancellationToken ct = default)
    {
        var medicos = await _medicos.ListarAsync(soloActivos, especialidadId, ct);
        return medicos.Select(ADto).ToList();
    }

    public async Task<MedicoDto> ObtenerPorIdAsync(int id, CancellationToken ct = default)
    {
        var medico = await ObtenerOFallarAsync(id, ct);
        return ADto(medico);
    }

    public async Task<MedicoDto> CrearAsync(CrearMedicoDto dto, CancellationToken ct = default)
    {
        ValidarDatos(dto.Nombre, dto.Apellido, dto.Exequatur, dto.Telefono, dto.Email);
        var cedula = NormalizarCedula(dto.Cedula);
        var exequatur = dto.Exequatur.Trim();

        var especialidad = await ObtenerEspecialidadActivaAsync(dto.EspecialidadId, ct);

        if (await _medicos.ExisteCedulaAsync(cedula, ct))
        {
            throw new ConflictoException("Ya existe un médico con esa cédula.");
        }

        if (await _medicos.ExisteExequaturAsync(exequatur, null, ct))
        {
            throw new ConflictoException("Ya existe un médico con ese exequátur.");
        }

        var medico = new Medico
        {
            Nombre = dto.Nombre.Trim(),
            Apellido = dto.Apellido.Trim(),
            Cedula = cedula,
            Exequatur = exequatur,
            Telefono = Opcional(dto.Telefono),
            Email = Opcional(dto.Email),
            EspecialidadId = especialidad.Id,
            Especialidad = especialidad
        };

        await _medicos.AgregarAsync(medico, ct);
        await _medicos.GuardarCambiosAsync(ct);

        return ADto(medico);
    }

    public async Task<MedicoDto> ActualizarAsync(int id, ActualizarMedicoDto dto, CancellationToken ct = default)
    {
        ValidarDatos(dto.Nombre, dto.Apellido, dto.Exequatur, dto.Telefono, dto.Email);
        var exequatur = dto.Exequatur.Trim();

        var medico = await ObtenerOFallarAsync(id, ct);

        if (await _medicos.ExisteExequaturAsync(exequatur, id, ct))
        {
            throw new ConflictoException("Ya existe un médico con ese exequátur.");
        }

        if (dto.EspecialidadId != medico.EspecialidadId)
        {
            var nueva = await ObtenerEspecialidadActivaAsync(dto.EspecialidadId, ct);
            medico.Especialidad = nueva;
            medico.EspecialidadId = nueva.Id;
        }

        medico.Nombre = dto.Nombre.Trim();
        medico.Apellido = dto.Apellido.Trim();
        medico.Exequatur = exequatur;
        medico.Telefono = Opcional(dto.Telefono);
        medico.Email = Opcional(dto.Email);

        await _medicos.GuardarCambiosAsync(ct);

        return ADto(medico);
    }

    public async Task DesactivarAsync(int id, CancellationToken ct = default)
    {
        var medico = await ObtenerOFallarAsync(id, ct);

        medico.Activo = false;

        await _medicos.GuardarCambiosAsync(ct);
    }

    private async Task<Medico> ObtenerOFallarAsync(int id, CancellationToken ct)
    {
        var medico = await _medicos.ObtenerPorIdAsync(id, ct);

        return medico
            ?? throw new RecursoNoEncontradoException($"No existe un médico con id {id}.");
    }

    private async Task<Especialidad> ObtenerEspecialidadActivaAsync(int especialidadId, CancellationToken ct)
    {
        var especialidad = await _especialidades.ObtenerPorIdAsync(especialidadId, ct);

        if (especialidad is null || !especialidad.Activo)
        {
            throw new ValidacionException("La especialidad indicada no existe o está inactiva.");
        }

        return especialidad;
    }

    private static void ValidarDatos(
        string nombre,
        string apellido,
        string exequatur,
        string? telefono,
        string? email)
    {
        if (string.IsNullOrWhiteSpace(nombre))
        {
            throw new ValidacionException("El nombre es obligatorio.");
        }

        if (string.IsNullOrWhiteSpace(apellido))
        {
            throw new ValidacionException("El apellido es obligatorio.");
        }

        if (string.IsNullOrWhiteSpace(exequatur))
        {
            throw new ValidacionException("El exequátur es obligatorio.");
        }

        ValidarLongitud("El nombre", nombre, MaxNombre);
        ValidarLongitud("El apellido", apellido, MaxApellido);
        ValidarLongitud("El exequátur", exequatur, MaxExequatur);
        ValidarLongitud("El teléfono", telefono, MaxTelefono);
        ValidarLongitud("El correo electrónico", email, MaxEmail);

        ValidarEmail(email);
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

    private static MedicoDto ADto(Medico m) => new(
        m.Id,
        m.Nombre,
        m.Apellido,
        m.Cedula,
        m.Exequatur,
        m.Telefono,
        m.Email,
        m.EspecialidadId,
        m.Especialidad.Nombre,
        m.Activo);
}