using HospitalAPI.Domain.Enums;

namespace HospitalAPI.Application.DTOs.Pacientes;

public record CrearPacienteDto(
    string Nombre,
    string Apellido,
    string Cedula,
    DateOnly FechaNacimiento,
    Sexo Sexo,
    string? Telefono,
    string? Email,
    string? Direccion);