using Fisioterapia.Application.Interfaces.Repository;
using Fisioterapia.Domain.Entities;
using Fisioterapia.Infrastructure.Context;
using Fisioterapia.Infrastructure.Models;

namespace Fisioterapia.Infrastructure.Repositories;

public class PacienteRepository(FisioterapiaDbContext db)
    : Repository<Paciente, PacienteModel>(db), IPacienteRepository
{
    protected override Paciente ToEntity(PacienteModel m) => new()
    {
        Id = m.Id,
        Nombre = m.Nombre,
        Apellido = m.Apellido,
        Edad = m.Edad,
        Email = m.Email,
        Telefono = m.Telefono,
        Activo = m.Activo,
        FechaRegistro = m.FechaRegistro,
        Antecedentes = m.Antecedentes
    };

    protected override void CopyToModel(Paciente e, PacienteModel m)
    {
        m.Nombre = e.Nombre;
        m.Apellido = e.Apellido;
        m.Edad = e.Edad;
        m.Email = e.Email;
        m.Telefono = e.Telefono;
        m.Activo = e.Activo;
        m.FechaRegistro = e.FechaRegistro;
        m.Antecedentes = e.Antecedentes;
    }
}
