namespace HospitalAPI.Application.DTOs.Especialidades;

public record EspecialidadDto(
    int Id,
    string Nombre,
    string? Descripcion,
    bool Activo);