using Fisioterapia.Application.Interfaces.Repository;
using Fisioterapia.Domain.Entities;
using Fisioterapia.Infrastructure.Context;
using Fisioterapia.Infrastructure.Models;

namespace Fisioterapia.Infrastructure.Repositories;

public class TerapiaRepository(FisioterapiaDbContext db)
    : Repository<Terapia, TerapiaModel>(db), ITerapiaRepository
{
    protected override Terapia ToEntity(TerapiaModel m) => new()
    {
        Id = m.Id,
        Nombre = m.Nombre,
        Descripcion = m.Descripcion,
        DuracionMinutos = m.DuracionMinutos,
        Precio = m.Precio,
        Activo = m.Activo
    };

    protected override void CopyToModel(Terapia e, TerapiaModel m)
    {
        m.Nombre = e.Nombre;
        m.Descripcion = e.Descripcion;
        m.DuracionMinutos = e.DuracionMinutos;
        m.Precio = e.Precio;
        m.Activo = e.Activo;
    }
}
