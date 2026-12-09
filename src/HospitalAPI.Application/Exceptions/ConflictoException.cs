namespace HospitalAPI.Application.Exceptions;

public class ConflictoException : Exception
{
    public ConflictoException(string mensaje) : base(mensaje)
    {
    }
}