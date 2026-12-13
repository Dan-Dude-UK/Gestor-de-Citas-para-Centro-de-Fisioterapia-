using Fisioterapia.Domain.Core;

namespace Fisioterapia.Domain.Entities;

// Fisioterapeuta
public class Terapeuta : BasePersona
{
    public string Especialidad { get; set; } = string.Empty;
    public string NumeroLicencia { get; set; } = string.Empty;
}
