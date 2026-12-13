using Fisioterapia.Application.Dtos.DtoCita;
using Fisioterapia.Application.Exceptions;
using Fisioterapia.Domain.Enums;
using Fisioterapia.Application.Interfaces.Repository;
using Fisioterapia.Application.Interfaces.Service;
using Fisioterapia.Domain.Entities;

namespace Fisioterapia.Application.Services;

public class CitaServices(ICitaRepository repo, IPacienteRepository pacientes, ITerapeutaRepository terapeutas,
    ITerapiaRepository terapias, IHorarioRepository horarios,
    ITratamientoRepository tratamientos, IPagoRepository pagos)
    : CrudServices<Cita, ReadCitaDto, CreateCitaDto>(repo), ICitaServices
{
    protected override ReadCitaDto ToDto(Cita e) => new()
    {
        Id = e.Id,
        PacienteId = e.PacienteId,
        TerapeutaId = e.TerapeutaId,
        TerapiaId = e.TerapiaId,
        TratamientoId = e.TratamientoId,
        FechaHora = e.FechaHora,
        DuracionMinutos = e.DuracionMinutos,
        Costo = e.Costo,
        Estado = e.Estado,
        Notas = e.Notas
    };

    protected override void Aplicar(CreateCitaDto dto, Cita e)
    {
        e.PacienteId = dto.PacienteId;
        e.TerapeutaId = dto.TerapeutaId;
        e.TerapiaId = dto.TerapiaId;
        e.TratamientoId = dto.TratamientoId;
        e.FechaHora = dto.FechaHora!.Value;
        e.Notas = dto.Notas;
    }

    // Reglas de agenda. Tambien completa duracion y costo segun la terapia.
    protected override async Task Validar(Cita c)
    {
        if (await pacientes.GetById(c.PacienteId) is not { Activo: true })
            throw new ReglaNegocioException("El paciente no existe o esta inactivo.");

        if (await terapeutas.GetById(c.TerapeutaId) is not { Activo: true })
            throw new ReglaNegocioException("El terapeuta no existe o esta inactivo.");

        if (await terapias.GetById(c.TerapiaId) is not { Activo: true } terapia)
            throw new ReglaNegocioException("La terapia no existe o esta inactiva.");

        c.DuracionMinutos = terapia.DuracionMinutos;
        c.Costo = terapia.Precio;

        var fin = c.FechaHora.AddMinutes(c.DuracionMinutos);
        var dia = (DiaSemana)c.FechaHora.DayOfWeek;
        var enHorario = fin.Date == c.FechaHora.Date && (await horarios.GetByTerapeuta(c.TerapeutaId)).Any(h =>
            h.Dia == dia
            && TimeOnly.FromDateTime(c.FechaHora) >= h.HoraInicio
            && TimeOnly.FromDateTime(fin) <= h.HoraFin);
        if (!enHorario)
            throw new ReglaNegocioException("La cita esta fuera del horario del terapeuta.");

        if (await repo.HayCruce(c.Id, c.PacienteId, c.TerapeutaId, c.FechaHora, fin))
            throw new ReglaNegocioException("El paciente o el terapeuta ya tiene una cita a esa hora.");

        if (c.TratamientoId is int tratamientoId)
        {
            var t = await tratamientos.GetById(tratamientoId);
            if (t is null || t.PacienteId != c.PacienteId || t.Estado != EstadoTratamiento.Activo)
                throw new ReglaNegocioException("El tratamiento no existe, no esta activo o es de otro paciente.");

            if (await repo.ContarSesiones(tratamientoId, c.Id) >= t.TotalSesiones)
                throw new ReglaNegocioException("El tratamiento ya tiene todas sus sesiones agendadas.");
        }

        if ((await pagos.GetByCita(c.Id)).Sum(p => p.Monto) > c.Costo)
            throw new ReglaNegocioException("Lo ya pagado supera el costo de la nueva terapia.");
    }

    public override async Task Update(int id, CreateCitaDto dto)
    {
        if ((await Buscar(id)).Estado != EstadoCita.Programada)
            throw new ReglaNegocioException("Solo se pueden modificar citas programadas.");
        await base.Update(id, dto);
    }

    public async Task CambiarEstado(int id, EstadoCita estado)
    {
        var c = await Buscar(id);
        if (c.Estado != EstadoCita.Programada)
            throw new ReglaNegocioException($"La cita ya esta en estado {c.Estado}.");
        if (estado == EstadoCita.Cancelada && (await pagos.GetByCita(id)).Any())
            throw new ReglaNegocioException("La cita tiene pagos; eliminelos antes de cancelarla.");
        c.Estado = estado;
        await repo.Update(c);
    }

    public override async Task Delete(int id)
    {
        await Buscar(id);
        if ((await pagos.GetByCita(id)).Any())
            throw new ReglaNegocioException("La cita tiene pagos registrados y no se puede borrar.");
        await repo.Delete(id);
    }

    public async Task<IEnumerable<ReadCitaDto>> GetAgenda(int terapeutaId, DateOnly fecha) =>
        (await repo.GetPorFecha(terapeutaId, fecha)).OrderBy(c => c.FechaHora).Select(ToDto).ToList();
}
