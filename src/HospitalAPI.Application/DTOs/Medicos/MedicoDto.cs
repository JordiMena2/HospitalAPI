namespace HospitalAPI.Application.DTOs.Medicos;

public record MedicoDto(
    int Id,
    string Nombre,
    string Apellido,
    string Cedula,
    string Exequatur,
    string? Telefono,
    string? Email,
    int EspecialidadId,
    string Especialidad,
    bool Activo);