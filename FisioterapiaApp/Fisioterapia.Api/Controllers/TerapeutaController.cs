using Fisioterapia.Application.Dtos.DtoTerapeuta;
using Fisioterapia.Application.Interfaces.Service;

namespace Fisioterapia.Api.Controllers;

public class TerapeutaController(ITerapeutaServices services)
    : CrudController<ReadTerapeutaDto, CreateTerapeutaDto>(services);
