using Fisioterapia.Application.Dtos.DtoPago;
using Fisioterapia.Application.Exceptions;
using Fisioterapia.Domain.Enums;
using Fisioterapia.Application.Interfaces.Repository;
using Fisioterapia.Application.Interfaces.Service;
using Fisioterapia.Domain.Entities;

namespace Fisioterapia.Application.Services;

public class PagoServices(IPagoRepository repo, ICitaRepository citas)
    : CrudServices<Pago, ReadPagoDto, CreatePagoDto>(repo), IPagoServices
{
    protected override ReadPagoDto ToDto(Pago e) => new()
    {
        Id = e.Id,
        CitaId = e.CitaId,
        Monto = e.Monto,
        FechaPago = e.FechaPago,
        Metodo = e.Metodo
    };

    protected override void Aplicar(CreatePagoDto dto, Pago e)
    {
        e.CitaId = dto.CitaId;
        e.Monto = dto.Monto;
        e.Metodo = dto.Metodo!.Value;
        if (e.Id == 0) e.FechaPago = DateTime.Now;
    }

    protected override async Task Validar(Pago p)
    {
        var cita = await citas.GetById(p.CitaId);
        if (cita is null || cita.Estado == EstadoCita.Cancelada)
            throw new ReglaNegocioException("La cita no existe o esta cancelada.");

        var otros = (await repo.GetByCita(p.CitaId)).Where(o => o.Id != p.Id).Sum(o => o.Monto);
        if (otros + p.Monto > cita.Costo)
            throw new ReglaNegocioException($"El pago excede el saldo pendiente ({cita.Costo - otros:0.00}).");
    }

    public async Task<ReadSaldoDto> GetSaldo(int citaId)
    {
        var cita = await citas.GetById(citaId)
            ?? throw new NoEncontradoException($"No existe Cita con id {citaId}.");
        var pagado = (await repo.GetByCita(citaId)).Sum(p => p.Monto);
        return new ReadSaldoDto { CitaId = citaId, Costo = cita.Costo, Pagado = pagado, Pendiente = cita.Costo - pagado };
    }
}
