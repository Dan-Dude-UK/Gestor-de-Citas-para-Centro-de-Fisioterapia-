namespace Fisioterapia.Domain.Core;

// Datos comunes de Paciente y Terapeuta (herencia)
public class BasePersona : BaseEntity
{
    public string Nombre { get; set; } = string.Empty;
    public string Apellido { get; set; } = string.Empty;
    public int Edad { get; set; }
    public string Email { get; set; } = string.Empty;
    public string Telefono { get; set; } = string.Empty;
    public bool Activo { get; set; } = true;
}
