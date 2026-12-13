using Fisioterapia.Application.Interfaces.Repository;
using Fisioterapia.Domain.Entities;
using Fisioterapia.Infrastructure.Context;
using Fisioterapia.Infrastructure.Models;

namespace Fisioterapia.Infrastructure.Repositories;

public class HorarioRepository(FisioterapiaDbContext db)
    : Repository<Horario, HorarioModel>(db), IHorarioRepository
{
    protected override Horario ToEntity(HorarioModel m) => new()
    {
        Id = m.Id,
        TerapeutaId = m.TerapeutaId,
        Dia = m.Dia,
        HoraInicio = m.HoraInicio,
        HoraFin = m.HoraFin
    };

    protected override void CopyToModel(Horario e, HorarioModel m)
    {
        m.TerapeutaId = e.TerapeutaId;
        m.Dia = e.Dia;
        m.HoraInicio = e.HoraInicio;
        m.HoraFin = e.HoraFin;
    }

    public async Task<IEnumerable<Horario>> GetByTerapeuta(int terapeutaId) =>
        await Listar(h => h.TerapeutaId == terapeutaId);
}
