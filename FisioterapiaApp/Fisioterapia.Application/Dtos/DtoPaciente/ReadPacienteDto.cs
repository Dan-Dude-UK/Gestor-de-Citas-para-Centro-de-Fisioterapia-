using Fisioterapia.Application.Interfaces.Service;

namespace Fisioterapia.Application.Dtos.DtoPaciente;

public class ReadPacienteDto : IReadDto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Apellido { get; set; } = string.Empty;
    public int Edad { get; set; }
    public string Email { get; set; } = string.Empty;
    public string Telefono { get; set; } = string.Empty;
    public bool Activo { get; set; }
    public DateTime FechaRegistro { get; set; }
    public string Antecedentes { get; set; } = string.Empty;
}
