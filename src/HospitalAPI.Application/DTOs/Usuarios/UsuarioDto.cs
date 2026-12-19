using HospitalAPI.Domain.Enums;

namespace HospitalAPI.Application.DTOs.Usuarios;

public record UsuarioDto(
    int Id,
    string NombreCompleto,
    string Email,
    Rol Rol,
    bool Activo);