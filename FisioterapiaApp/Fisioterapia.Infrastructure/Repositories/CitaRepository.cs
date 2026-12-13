using Fisioterapia.Application.Interfaces.Repository;
using Fisioterapia.Domain.Entities;
using Fisioterapia.Domain.Enums;
using Fisioterapia.Infrastructure.Context;
using Fisioterapia.Infrastructure.Models;
using Microsoft.EntityFrameworkCore;

namespace Fisioterapia.Infrastructure.Repositories;

public class CitaRepository(FisioterapiaDbContext db)
    : Repository<Cita, CitaModel>(db), ICitaRepository
{
    protected override Cita ToEntity(CitaModel m) => new()
    {
        Id = m.Id,
        PacienteId = m.PacienteId,
        TerapeutaId = m.TerapeutaId,
        TerapiaId = m.TerapiaId,
        TratamientoId = m.TratamientoId,
        FechaHora = m.FechaHora,
        DuracionMinutos = m.DuracionMinutos,
        Costo = m.Costo,
        Estado = m.Estado,
        Notas = m.Notas
    };

    protected override void CopyToModel(Cita e, CitaModel m)
    {
        m.PacienteId = e.PacienteId;
        m.TerapeutaId = e.TerapeutaId;
        m.TerapiaId = e.TerapiaId;
        m.TratamientoId = e.TratamientoId;
        m.FechaHora = e.FechaHora;
        m.DuracionMinutos = e.DuracionMinutos;
        m.Costo = e.Costo;
        m.Estado = e.Estado;
        m.Notas = e.Notas;
    }

    public async Task<IEnumerable<Cita>> GetPorFecha(int terapeutaId, DateOnly fecha)
    {
        var desde = fecha.ToDateTime(TimeOnly.MinValue);
        var hasta = desde.AddDays(1);
        return await Listar(c => c.TerapeutaId == terapeutaId && c.FechaHora >= desde && c.FechaHora < hasta);
    }

    // Citas no canceladas del mismo paciente o terapeuta que se cruzan con el rango [inicio, fin)
    public async Task<bool> HayCruce(int citaId, int pacienteId, int terapeutaId, DateTime inicio, DateTime fin) =>
        await Set.AnyAsync(c => c.Id != citaId
            && c.Estado != EstadoCita.Cancelada
            && (c.PacienteId == pacienteId || c.TerapeutaId == terapeutaId)
            && c.FechaHora < fin
            && c.FechaHora.AddMinutes(c.DuracionMinutos) > inicio);

    public async Task<int> ContarSesiones(int tratamientoId, int excluirCitaId) =>
        await Set.CountAsync(c => c.TratamientoId == tratamientoId
            && c.Id != excluirCitaId
            && c.Estado != EstadoCita.Cancelada);
}
