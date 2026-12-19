namespace HospitalAPI.Application.Interfaces;

public interface IHasheadorContrasenas
{
    string Hashear(string contrasena);
    bool Verificar(string hash, string contrasena);
}