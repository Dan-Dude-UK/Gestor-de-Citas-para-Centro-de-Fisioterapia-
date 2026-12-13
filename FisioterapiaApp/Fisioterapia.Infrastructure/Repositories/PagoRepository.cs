using Fisioterapia.Application.Interfaces.Repository;
using Fisioterapia.Domain.Entities;
using Fisioterapia.Infrastructure.Context;
using Fisioterapia.Infrastructure.Models;

namespace Fisioterapia.Infrastructure.Repositories;

public class PagoRepository(FisioterapiaDbContext db)
    : Repository<Pago, PagoModel>(db), IPagoRepository
{
    protected override Pago ToEntity(PagoModel m) => new()
    {
        Id = m.Id,
        CitaId = m.CitaId,
        Monto = m.Monto,
        FechaPago = m.FechaPago,
        Metodo = m.Metodo
    };

    protected override void CopyToModel(Pago e, PagoModel m)
    {
        m.CitaId = e.CitaId;
        m.Monto = e.Monto;
        m.FechaPago = e.FechaPago;
        m.Metodo = e.Metodo;
    }

    public async Task<IEnumerable<Pago>> GetByCita(int citaId) =>
        await Listar(p => p.CitaId == citaId);
}
