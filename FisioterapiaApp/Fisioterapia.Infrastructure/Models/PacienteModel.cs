using Fisioterapia.Domain.Core;

namespace Fisioterapia.Infrastructure.Models;

public class PacienteModel : BasePersona
{
    public DateTime FechaRegistro { get; set; }
    public string Antecedentes { get; set; } = string.Empty;
}
