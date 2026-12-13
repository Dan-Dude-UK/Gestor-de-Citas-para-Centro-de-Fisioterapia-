using Fisioterapia.Application.Interfaces.Service;

namespace Fisioterapia.Application.Dtos.DtoTerapia;

public class ReadTerapiaDto : IReadDto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public int DuracionMinutos { get; set; }
    public decimal Precio { get; set; }
    public bool Activo { get; set; }
}
