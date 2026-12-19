using HospitalAPI.Application.Interfaces;
using HospitalAPI.Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace HospitalAPI.Infrastructure.Security;

public class HasheadorContrasenas : IHasheadorContrasenas
{
    private readonly PasswordHasher<Usuario> _hasher = new();

    public string Hashear(string contrasena)
    {
        return _hasher.HashPassword(new Usuario(), contrasena);
    }

    public bool Verificar(string hash, string contrasena)
    {
        var resultado = _hasher.VerifyHashedPassword(new Usuario(), hash, contrasena);
        return resultado != PasswordVerificationResult.Failed;
    }
}