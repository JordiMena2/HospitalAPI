namespace HospitalAPI.Application.DTOs.Medicos;

public record CrearMedicoDto(
    string Nombre,
    string Apellido,
    string Cedula,
    string Exequatur,
    string? Telefono,
    string? Email,
    int EspecialidadId);