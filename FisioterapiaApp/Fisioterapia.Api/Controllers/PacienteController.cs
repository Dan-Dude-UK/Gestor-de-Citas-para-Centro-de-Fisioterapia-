using Fisioterapia.Application.Dtos.DtoPaciente;
using Fisioterapia.Application.Interfaces.Service;

namespace Fisioterapia.Api.Controllers;

public class PacienteController(IPacienteServices services)
    : CrudController<ReadPacienteDto, CreatePacienteDto>(services);
