using Fisioterapia.Domain.Entities;

namespace Fisioterapia.Application.Interfaces.Repository;

public interface ICitaRepository : IRepository<Cita>
{
    Task<IEnumerable<Cita>> GetPorFecha(int terapeutaId, DateOnly fecha);
    Task<bool> HayCruce(int citaId, int pacienteId, int terapeutaId, DateTime inicio, DateTime fin);
    Task<int> ContarSesiones(int tratamientoId, int excluirCitaId);
}
