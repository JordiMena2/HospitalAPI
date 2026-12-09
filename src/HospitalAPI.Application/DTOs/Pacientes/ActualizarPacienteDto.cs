using HospitalAPI.Domain.Enums;

namespace HospitalAPI.Application.DTOs.Pacientes;

public record ActualizarPacienteDto(
    string Nombre,
    string Apellido,
    DateOnly FechaNacimiento,
    Sexo Sexo,
    string? Telefono,
    string? Email,
    string? Direccion);