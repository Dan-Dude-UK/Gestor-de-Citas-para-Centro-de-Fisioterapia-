using Fisioterapia.Application.Dtos.DtoTratamiento;
using Fisioterapia.Application.Exceptions;
using Fisioterapia.Domain.Enums;
using Fisioterapia.Application.Interfaces.Repository;
using Fisioterapia.Application.Interfaces.Service;
using Fisioterapia.Domain.Entities;

namespace Fisioterapia.Application.Services;

public class TratamientoServices(ITratamientoRepository repo, IPacienteRepository pacientes,
    ITerapeutaRepository terapeutas, ICitaRepository citas)
    : CrudServices<Tratamiento, ReadTratamientoDto, CreateTratamientoDto>(repo), ITratamientoServices
{
    protected override ReadTratamientoDto ToDto(Tratamiento e) => new()
    {
        Id = e.Id,
        PacienteId = e.PacienteId,
        TerapeutaId = e.TerapeutaId,
        Diagnostico = e.Diagnostico,
        Objetivo = e.Objetivo,
        TotalSesiones = e.TotalSesiones,
        FechaInicio = e.FechaInicio,
        Estado = e.Estado
    };

    protected override void Aplicar(CreateTratamientoDto dto, Tratamiento e)
    {
        e.PacienteId = dto.PacienteId;
        e.TerapeutaId = dto.TerapeutaId;
        e.Diagnostico = dto.Diagnostico;
        e.Objetivo = dto.Objetivo;
        e.TotalSesiones = dto.TotalSesiones;
        e.FechaInicio = dto.FechaInicio!.Value;
    }

    protected override async Task Validar(Tratamiento t)
    {
        if (await pacientes.GetById(t.PacienteId) is not { Activo: true })
            throw new ReglaNegocioException("El paciente no existe o esta inactivo.");

        if (await terapeutas.GetById(t.TerapeutaId) is not { Activo: true })
            throw new ReglaNegocioException("El terapeuta no existe o esta inactivo.");

        if (t.Id == 0) return;

        var agendadas = await citas.ContarSesiones(t.Id, 0);
        if (t.TotalSesiones < agendadas)
            throw new ReglaNegocioException($"Ya hay {agendadas} sesiones agendadas en este tratamiento.");

        var anterior = await Buscar(t.Id);
        if (anterior.PacienteId != t.PacienteId && (await citas.GetAll()).Any(c => c.TratamientoId == t.Id))
            throw new ReglaNegocioException("No se puede cambiar el paciente de un tratamiento con citas.");
    }

    public async Task CambiarEstado(int id, EstadoTratamiento estado)
    {
        var t = await Buscar(id);
        t.Estado = estado;
        await repo.Update(t);
    }

    public override async Task Delete(int id)
    {
        await Buscar(id);
        if ((await citas.GetAll()).Any(c => c.TratamientoId == id))
            throw new ReglaNegocioException("El tratamiento tiene citas; suspendalo en lugar de borrarlo.");
        await repo.Delete(id);
    }
}
