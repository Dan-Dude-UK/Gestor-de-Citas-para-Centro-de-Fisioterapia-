using Fisioterapia.Application.Dtos.DtoPaciente;
using Fisioterapia.Application.Interfaces.Repository;
using Fisioterapia.Application.Interfaces.Service;
using Fisioterapia.Domain.Entities;

namespace Fisioterapia.Application.Services;

public class PacienteServices(IPacienteRepository repo)
    : CrudServices<Paciente, ReadPacienteDto, CreatePacienteDto>(repo), IPacienteServices
{
    protected override ReadPacienteDto ToDto(Paciente e) => new()
    {
        Id = e.Id,
        Nombre = e.Nombre,
        Apellido = e.Apellido,
        Edad = e.Edad,
        Email = e.Email,
        Telefono = e.Telefono,
        Activo = e.Activo,
        FechaRegistro = e.FechaRegistro,
        Antecedentes = e.Antecedentes
    };

    protected override void Aplicar(CreatePacienteDto dto, Paciente e)
    {
        e.Nombre = dto.Nombre;
        e.Apellido = dto.Apellido;
        e.Edad = dto.Edad;
        e.Email = dto.Email;
        e.Telefono = dto.Telefono;
        e.Antecedentes = dto.Antecedentes;
        if (e.Id == 0) e.FechaRegistro = DateTime.Now;
    }

    // Baja logica: se conserva el historial de citas y pagos
    public override async Task Delete(int id)
    {
        var e = await Buscar(id);
        e.Activo = false;
        await repo.Update(e);
    }

    protected override bool Visible(Paciente e) => e.Activo;
}
