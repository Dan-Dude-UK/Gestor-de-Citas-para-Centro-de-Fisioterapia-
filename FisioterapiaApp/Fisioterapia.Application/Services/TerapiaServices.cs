using Fisioterapia.Application.Dtos.DtoTerapia;
using Fisioterapia.Application.Interfaces.Repository;
using Fisioterapia.Application.Interfaces.Service;
using Fisioterapia.Domain.Entities;

namespace Fisioterapia.Application.Services;

public class TerapiaServices(ITerapiaRepository repo)
    : CrudServices<Terapia, ReadTerapiaDto, CreateTerapiaDto>(repo), ITerapiaServices
{
    protected override ReadTerapiaDto ToDto(Terapia e) => new()
    {
        Id = e.Id,
        Nombre = e.Nombre,
        Descripcion = e.Descripcion,
        DuracionMinutos = e.DuracionMinutos,
        Precio = e.Precio,
        Activo = e.Activo
    };

    protected override void Aplicar(CreateTerapiaDto dto, Terapia e)
    {
        e.Nombre = dto.Nombre;
        e.Descripcion = dto.Descripcion;
        e.DuracionMinutos = dto.DuracionMinutos;
        e.Precio = dto.Precio;
    }

    // Baja logica: se conserva el historial de citas y pagos
    public override async Task Delete(int id)
    {
        var e = await Buscar(id);
        e.Activo = false;
        await repo.Update(e);
    }

    protected override bool Visible(Terapia e) => e.Activo;
}
