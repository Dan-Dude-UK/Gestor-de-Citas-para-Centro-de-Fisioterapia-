using Fisioterapia.Application.Dtos.DtoHorario;
using Fisioterapia.Application.Interfaces.Service;

namespace Fisioterapia.Api.Controllers;

public class HorarioController(IHorarioServices services)
    : CrudController<ReadHorarioDto, CreateHorarioDto>(services);
