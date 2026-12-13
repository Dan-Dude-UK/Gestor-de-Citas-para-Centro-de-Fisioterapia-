using Fisioterapia.Application.Interfaces.Service;
using Microsoft.AspNetCore.Mvc;

namespace Fisioterapia.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public abstract class CrudController<TRead, TCreate>(ICrudServices<TRead, TCreate> services) : ControllerBase
    where TRead : IReadDto
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<TRead>>> GetAll() => Ok(await services.GetAll());

    [HttpGet("{id:int}")]
    public async Task<ActionResult<TRead>> GetById(int id) => Ok(await services.GetById(id));

    [HttpPost]
    public async Task<ActionResult<TRead>> Add(TCreate dto)
    {
        var creado = await services.Add(dto);
        return CreatedAtAction(nameof(GetById), new { id = creado.Id }, creado);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult> Update(int id, TCreate dto)
    {
        await services.Update(id, dto);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<ActionResult> Delete(int id)
    {
        await services.Delete(id);
        return NoContent();
    }
}
