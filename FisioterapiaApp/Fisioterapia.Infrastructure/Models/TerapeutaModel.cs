using Fisioterapia.Domain.Core;

namespace Fisioterapia.Infrastructure.Models;

public class TerapeutaModel : BasePersona
{
    public string Especialidad { get; set; } = string.Empty;
    public string NumeroLicencia { get; set; } = string.Empty;
}
