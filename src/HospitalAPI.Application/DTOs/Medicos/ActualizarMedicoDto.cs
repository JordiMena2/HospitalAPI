namespace HospitalAPI.Application.DTOs.Medicos;

public record ActualizarMedicoDto(
    string Nombre,
    string Apellido,
    string Exequatur,
    string? Telefono,
    string? Email,
    int EspecialidadId);