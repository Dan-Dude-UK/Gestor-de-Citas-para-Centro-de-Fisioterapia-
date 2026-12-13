using Fisioterapia.Domain.Enums;
using Fisioterapia.Infrastructure.Models;
using Microsoft.EntityFrameworkCore;

namespace Fisioterapia.Infrastructure.Context;

public class FisioterapiaDbContext(DbContextOptions<FisioterapiaDbContext> options) : DbContext(options)
{
    public DbSet<PacienteModel> Pacientes => Set<PacienteModel>();
    public DbSet<TerapeutaModel> Terapeutas => Set<TerapeutaModel>();
    public DbSet<TerapiaModel> Terapias => Set<TerapiaModel>();
    public DbSet<HorarioModel> Horarios => Set<HorarioModel>();
    public DbSet<TratamientoModel> Tratamientos => Set<TratamientoModel>();
    public DbSet<CitaModel> Citas => Set<CitaModel>();
    public DbSet<PagoModel> Pagos => Set<PagoModel>();

    protected override void ConfigureConventions(ModelConfigurationBuilder config)
    {
        config.Properties<decimal>().HavePrecision(10, 2);
    }

    protected override void OnModelCreating(ModelBuilder model)
    {
        // Relaciones (llaves foraneas). Restrict: no se borra un registro que otros usan.
        model.Entity<HorarioModel>().HasOne<TerapeutaModel>().WithMany().HasForeignKey(h => h.TerapeutaId).OnDelete(DeleteBehavior.Restrict);

        model.Entity<TratamientoModel>().HasOne<PacienteModel>().WithMany().HasForeignKey(t => t.PacienteId).OnDelete(DeleteBehavior.Restrict);
        model.Entity<TratamientoModel>().HasOne<TerapeutaModel>().WithMany().HasForeignKey(t => t.TerapeutaId).OnDelete(DeleteBehavior.Restrict);

        model.Entity<CitaModel>().HasOne<PacienteModel>().WithMany().HasForeignKey(c => c.PacienteId).OnDelete(DeleteBehavior.Restrict);
        model.Entity<CitaModel>().HasOne<TerapeutaModel>().WithMany().HasForeignKey(c => c.TerapeutaId).OnDelete(DeleteBehavior.Restrict);
        model.Entity<CitaModel>().HasOne<TerapiaModel>().WithMany().HasForeignKey(c => c.TerapiaId).OnDelete(DeleteBehavior.Restrict);
        model.Entity<CitaModel>().HasOne<TratamientoModel>().WithMany().HasForeignKey(c => c.TratamientoId).OnDelete(DeleteBehavior.Restrict);

        model.Entity<PagoModel>().HasOne<CitaModel>().WithMany().HasForeignKey(p => p.CitaId).OnDelete(DeleteBehavior.Restrict);

        DatosIniciales(model);
    }

    // Datos de ejemplo para probar la API desde el primer arranque
    private static void DatosIniciales(ModelBuilder model)
    {
        model.Entity<TerapiaModel>().HasData(
            new TerapiaModel { Id = 1, Nombre = "Terapia manual", Descripcion = "Movilizacion de articulaciones y tejidos blandos", DuracionMinutos = 45, Precio = 1500m },
            new TerapiaModel { Id = 2, Nombre = "Electroterapia", Descripcion = "Estimulacion electrica para dolor e inflamacion", DuracionMinutos = 30, Precio = 1000m },
            new TerapiaModel { Id = 3, Nombre = "Rehabilitacion deportiva", Descripcion = "Ejercicio terapeutico para lesiones deportivas", DuracionMinutos = 60, Precio = 2000m });

        model.Entity<TerapeutaModel>().HasData(
            new TerapeutaModel { Id = 1, Nombre = "Laura", Apellido = "Martinez", Edad = 34, Email = "laura@fisio.example", Telefono = "809-555-0101", Especialidad = "Traumatologia", NumeroLicencia = "FT-001" },
            new TerapeutaModel { Id = 2, Nombre = "Carlos", Apellido = "Perez", Edad = 41, Email = "carlos@fisio.example", Telefono = "809-555-0102", Especialidad = "Deportiva", NumeroLicencia = "FT-002" });

        model.Entity<HorarioModel>().HasData(
            new HorarioModel { Id = 1, TerapeutaId = 1, Dia = DiaSemana.Lunes, HoraInicio = new TimeOnly(8, 0), HoraFin = new TimeOnly(16, 0) },
            new HorarioModel { Id = 2, TerapeutaId = 1, Dia = DiaSemana.Martes, HoraInicio = new TimeOnly(8, 0), HoraFin = new TimeOnly(16, 0) },
            new HorarioModel { Id = 3, TerapeutaId = 1, Dia = DiaSemana.Miercoles, HoraInicio = new TimeOnly(8, 0), HoraFin = new TimeOnly(16, 0) },
            new HorarioModel { Id = 4, TerapeutaId = 1, Dia = DiaSemana.Jueves, HoraInicio = new TimeOnly(8, 0), HoraFin = new TimeOnly(16, 0) },
            new HorarioModel { Id = 5, TerapeutaId = 1, Dia = DiaSemana.Viernes, HoraInicio = new TimeOnly(8, 0), HoraFin = new TimeOnly(16, 0) },
            new HorarioModel { Id = 6, TerapeutaId = 2, Dia = DiaSemana.Lunes, HoraInicio = new TimeOnly(10, 0), HoraFin = new TimeOnly(18, 0) },
            new HorarioModel { Id = 7, TerapeutaId = 2, Dia = DiaSemana.Martes, HoraInicio = new TimeOnly(10, 0), HoraFin = new TimeOnly(18, 0) },
            new HorarioModel { Id = 8, TerapeutaId = 2, Dia = DiaSemana.Miercoles, HoraInicio = new TimeOnly(10, 0), HoraFin = new TimeOnly(18, 0) },
            new HorarioModel { Id = 9, TerapeutaId = 2, Dia = DiaSemana.Jueves, HoraInicio = new TimeOnly(10, 0), HoraFin = new TimeOnly(18, 0) },
            new HorarioModel { Id = 10, TerapeutaId = 2, Dia = DiaSemana.Viernes, HoraInicio = new TimeOnly(10, 0), HoraFin = new TimeOnly(18, 0) });

        model.Entity<PacienteModel>().HasData(
            new PacienteModel { Id = 1, Nombre = "Ana", Apellido = "Gomez", Edad = 29, Email = "ana@correo.example", Telefono = "809-555-0201", Antecedentes = "Esguince de tobillo", FechaRegistro = new DateTime(2026, 12, 1) },
            new PacienteModel { Id = 2, Nombre = "Luis", Apellido = "Rodriguez", Edad = 52, Email = "luis@correo.example", Telefono = "809-555-0202", Antecedentes = "Dolor lumbar cronico", FechaRegistro = new DateTime(2026, 12, 1) });
    }
}
