using System.ComponentModel.DataAnnotations;

namespace Fisioterapia.Application.Dtos.DtoTerapia;

public class CreateTerapiaDto
{
    [Required, StringLength(100)]
    public string Nombre { get; set; } = string.Empty;

    [StringLength(500)]
    public string Descripcion { get; set; } = string.Empty;

    [Range(15, 240)]
    public int DuracionMinutos { get; set; }

    [Range(1, 1000000)]
    public decimal Precio { get; set; }
}
