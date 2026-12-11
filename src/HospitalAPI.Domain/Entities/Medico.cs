namespace HospitalAPI.Domain.Entities;

public class Medico
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Apellido { get; set; } = string.Empty;
    public string Cedula { get; set; } = string.Empty;
    public string Exequatur { get; set; } = string.Empty;
    public string? Telefono { get; set; }
    public string? Email { get; set; }
    public int EspecialidadId { get; set; }
    public Especialidad Especialidad { get; set; } = null!;
    public bool Activo { get; set; } = true;
}