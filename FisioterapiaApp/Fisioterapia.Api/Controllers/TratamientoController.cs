using Fisioterapia.Application.Dtos.DtoTratamiento;
using Fisioterapia.Application.Interfaces.Service;
using Fisioterapia.Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace Fisioterapia.Api.Controllers;

public class TratamientoController(ITratamientoServices services)
    : CrudController<ReadTratamientoDto, CreateTratamientoDto>(services)
{
    [HttpPatch("{id:int}/estado")]
    public async Task<ActionResult> CambiarEstado(int id, [FromQuery] EstadoTratamiento estado)
    {
        await services.CambiarEstado(id, estado);
        return NoContent();
    }
}
