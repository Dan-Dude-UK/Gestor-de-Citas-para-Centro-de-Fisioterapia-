using Fisioterapia.Domain.Core;

namespace Fisioterapia.Infrastructure.Models;

public class TerapiaModel : BaseEntity
{
    public string Nombre { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public int DuracionMinutos { get; set; }
    public decimal Precio { get; set; }
    public bool Activo { get; set; } = true;
}
