using Fisioterapia.Domain.Core;

namespace Fisioterapia.Domain.Entities;

// Catalogo de terapias que ofrece el centro
public class Terapia : BaseEntity
{
    public string Nombre { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public int DuracionMinutos { get; set; }
    public decimal Precio { get; set; }
    public bool Activo { get; set; } = true;
}
