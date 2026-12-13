using Fisioterapia.Domain.Core;

namespace Fisioterapia.Domain.Entities;

// Paciente del centro
public class Paciente : BasePersona
{
    public DateTime FechaRegistro { get; set; }
    public string Antecedentes { get; set; } = string.Empty;
}
