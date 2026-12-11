namespace HospitalAPI.Application.DTOs.Especialidades;

public record ActualizarEspecialidadDto(
    string Nombre,
    string? Descripcion);