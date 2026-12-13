using Fisioterapia.Application.Dtos.DtoTerapeuta;
using Fisioterapia.Application.Interfaces.Repository;
using Fisioterapia.Application.Interfaces.Service;
using Fisioterapia.Domain.Entities;

namespace Fisioterapia.Application.Services;

public class TerapeutaServices(ITerapeutaRepository repo)
    : CrudServices<Terapeuta, ReadTerapeutaDto, CreateTerapeutaDto>(repo), ITerapeutaServices
{
    protected override ReadTerapeutaDto ToDto(Terapeuta e) => new()
    {
        Id = e.Id,
        Nombre = e.Nombre,
        Apellido = e.Apellido,
        Edad = e.Edad,
        Email = e.Email,
        Telefono = e.Telefono,
        Activo = e.Activo,
        Especialidad = e.Especialidad,
        NumeroLicencia = e.NumeroLicencia
    };

    protected override void Aplicar(CreateTerapeutaDto dto, Terapeuta e)
    {
        e.Nombre = dto.Nombre;
        e.Apellido = dto.Apellido;
        e.Edad = dto.Edad;
        e.Email = dto.Email;
        e.Telefono = dto.Telefono;
        e.Especialidad = dto.Especialidad;
        e.NumeroLicencia = dto.NumeroLicencia;
    }

    // Baja logica: se conserva el historial de citas y pagos
    public override async Task Delete(int id)
    {
        var e = await Buscar(id);
        e.Activo = false;
        await repo.Update(e);
    }

    protected override bool Visible(Terapeuta e) => e.Activo;
}
