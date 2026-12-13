using Fisioterapia.Application.Interfaces.Repository;
using Fisioterapia.Domain.Entities;
using Fisioterapia.Infrastructure.Context;
using Fisioterapia.Infrastructure.Models;

namespace Fisioterapia.Infrastructure.Repositories;

public class TratamientoRepository(FisioterapiaDbContext db)
    : Repository<Tratamiento, TratamientoModel>(db), ITratamientoRepository
{
    protected override Tratamiento ToEntity(TratamientoModel m) => new()
    {
        Id = m.Id,
        PacienteId = m.PacienteId,
        TerapeutaId = m.TerapeutaId,
        Diagnostico = m.Diagnostico,
        Objetivo = m.Objetivo,
        TotalSesiones = m.TotalSesiones,
        FechaInicio = m.FechaInicio,
        Estado = m.Estado
    };

    protected override void CopyToModel(Tratamiento e, TratamientoModel m)
    {
        m.PacienteId = e.PacienteId;
        m.TerapeutaId = e.TerapeutaId;
        m.Diagnostico = e.Diagnostico;
        m.Objetivo = e.Objetivo;
        m.TotalSesiones = e.TotalSesiones;
        m.FechaInicio = e.FechaInicio;
        m.Estado = e.Estado;
    }
}
