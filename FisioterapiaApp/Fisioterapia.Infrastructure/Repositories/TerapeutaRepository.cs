using Fisioterapia.Application.Interfaces.Repository;
using Fisioterapia.Domain.Entities;
using Fisioterapia.Infrastructure.Context;
using Fisioterapia.Infrastructure.Models;

namespace Fisioterapia.Infrastructure.Repositories;

public class TerapeutaRepository(FisioterapiaDbContext db)
    : Repository<Terapeuta, TerapeutaModel>(db), ITerapeutaRepository
{
    protected override Terapeuta ToEntity(TerapeutaModel m) => new()
    {
        Id = m.Id,
        Nombre = m.Nombre,
        Apellido = m.Apellido,
        Edad = m.Edad,
        Email = m.Email,
        Telefono = m.Telefono,
        Activo = m.Activo,
        Especialidad = m.Especialidad,
        NumeroLicencia = m.NumeroLicencia
    };

    protected override void CopyToModel(Terapeuta e, TerapeutaModel m)
    {
        m.Nombre = e.Nombre;
        m.Apellido = e.Apellido;
        m.Edad = e.Edad;
        m.Email = e.Email;
        m.Telefono = e.Telefono;
        m.Activo = e.Activo;
        m.Especialidad = e.Especialidad;
        m.NumeroLicencia = e.NumeroLicencia;
    }
}
