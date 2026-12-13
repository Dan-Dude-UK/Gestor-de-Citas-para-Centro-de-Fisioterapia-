using Fisioterapia.Application.Dtos.DtoPago;
using Fisioterapia.Application.Interfaces.Service;
using Microsoft.AspNetCore.Mvc;

namespace Fisioterapia.Api.Controllers;

public class PagoController(IPagoServices services)
    : CrudController<ReadPagoDto, CreatePagoDto>(services)
{
    // Cuanto se ha pagado y cuanto falta de una cita
    [HttpGet("saldo/{citaId:int}")]
    public async Task<ActionResult<ReadSaldoDto>> GetSaldo(int citaId) => Ok(await services.GetSaldo(citaId));
}
