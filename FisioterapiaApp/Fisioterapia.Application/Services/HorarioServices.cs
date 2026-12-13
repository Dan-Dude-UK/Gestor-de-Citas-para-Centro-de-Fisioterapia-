using Fisioterapia.Application.Dtos.DtoHorario;
using Fisioterapia.Application.Exceptions;
using Fisioterapia.Application.Interfaces.Repository;
using Fisioterapia.Application.Interfaces.Service;
using Fisioterapia.Domain.Entities;

namespace Fisioterapia.Application.Services;

public class HorarioServices(IHorarioRepository repo, ITerapeutaRepository terapeutas)
    : CrudServices<Horario, ReadHorarioDto, CreateHorarioDto>(repo), IHorarioServices
{
    protected override ReadHorarioDto ToDto(Horario e) => new()
    {
        Id = e.Id,
        TerapeutaId = e.TerapeutaId,
        Dia = e.Dia,
        HoraInicio = e.HoraInicio,
        HoraFin = e.HoraFin
    };

    protected override void Aplicar(CreateHorarioDto dto, Horario e)
    {
        e.TerapeutaId = dto.TerapeutaId;
        e.Dia = dto.Dia!.Value;
        e.HoraInicio = dto.HoraInicio!.Value;
        e.HoraFin = dto.HoraFin!.Value;
    }

    protected override async Task Validar(Horario h)
    {
        if (await terapeutas.GetById(h.TerapeutaId) is not { Activo: true })
            throw new ReglaNegocioException("El terapeuta no existe o esta inactivo.");

        if (h.HoraInicio >= h.HoraFin)
            throw new ReglaNegocioException("La hora de inicio debe ser menor que la hora de fin.");

        var cruce = (await repo.GetByTerapeuta(h.TerapeutaId)).Any(o =>
            o.Id != h.Id && o.Dia == h.Dia && h.HoraInicio < o.HoraFin && h.HoraFin > o.HoraInicio);
        if (cruce)
            throw new ReglaNegocioException("El terapeuta ya tiene un horario que se cruza ese dia.");
    }
}
