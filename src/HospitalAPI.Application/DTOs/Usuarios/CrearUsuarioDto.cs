using HospitalAPI.Domain.Enums;

namespace HospitalAPI.Application.DTOs.Usuarios;

public record CrearUsuarioDto(
    string NombreCompleto,
    string Email,
    string Contrasena,
    Rol Rol);