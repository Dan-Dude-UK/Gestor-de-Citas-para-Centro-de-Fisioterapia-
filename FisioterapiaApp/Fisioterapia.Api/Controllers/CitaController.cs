using Fisioterapia.Application.Dtos.DtoCita;
using Fisioterapia.Application.Interfaces.Service;
using Fisioterapia.Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace Fisioterapia.Api.Controllers;

public class CitaController(ICitaServices services)
    : CrudController<ReadCitaDto, CreateCitaDto>(services)
{
    // Agenda del dia de un terapeuta: /api/Cita/agenda?terapeutaId=1&fecha=2027-01-11
    [HttpGet("agenda")]
    public async Task<ActionResult<IEnumerable<ReadCitaDto>>> GetAgenda(int terapeutaId, DateOnly fecha) =>
        Ok(await services.GetAgenda(terapeutaId, fecha));

    [HttpPatch("{id:int}/estado")]
    public async Task<ActionResult> CambiarEstado(int id, [FromQuery] EstadoCita estado)
    {
        await services.CambiarEstado(id, estado);
        return NoContent();
    }
}
