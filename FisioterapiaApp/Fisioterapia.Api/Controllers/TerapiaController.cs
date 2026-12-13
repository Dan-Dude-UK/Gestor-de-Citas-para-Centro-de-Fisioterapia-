using Fisioterapia.Application.Dtos.DtoTerapia;
using Fisioterapia.Application.Interfaces.Service;

namespace Fisioterapia.Api.Controllers;

public class TerapiaController(ITerapiaServices services)
    : CrudController<ReadTerapiaDto, CreateTerapiaDto>(services);
