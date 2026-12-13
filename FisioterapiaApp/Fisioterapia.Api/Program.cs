using System.Text.Json.Serialization;
using Fisioterapia.Api.Middleware;
using Fisioterapia.Application.Interfaces.Repository;
using Fisioterapia.Application.Interfaces.Service;
using Fisioterapia.Application.Services;
using Fisioterapia.Infrastructure.Context;
using Fisioterapia.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Los enums viajan como texto ("Lunes", "Tarjeta") en lugar de numeros
builder.Services.AddControllers()
    .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

var MyConnectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<FisioterapiaDbContext>(option =>
{
    option.UseSqlServer(MyConnectionString);
});

// Repositorios
builder.Services.AddScoped<IPacienteRepository, PacienteRepository>();
builder.Services.AddScoped<ITerapeutaRepository, TerapeutaRepository>();
builder.Services.AddScoped<ITerapiaRepository, TerapiaRepository>();
builder.Services.AddScoped<IHorarioRepository, HorarioRepository>();
builder.Services.AddScoped<ITratamientoRepository, TratamientoRepository>();
builder.Services.AddScoped<ICitaRepository, CitaRepository>();
builder.Services.AddScoped<IPagoRepository, PagoRepository>();

// Servicios
builder.Services.AddScoped<IPacienteServices, PacienteServices>();
builder.Services.AddScoped<ITerapeutaServices, TerapeutaServices>();
builder.Services.AddScoped<ITerapiaServices, TerapiaServices>();
builder.Services.AddScoped<IHorarioServices, HorarioServices>();
builder.Services.AddScoped<ITratamientoServices, TratamientoServices>();
builder.Services.AddScoped<ICitaServices, CitaServices>();
builder.Services.AddScoped<IPagoServices, PagoServices>();

builder.Services.AddExceptionHandler<ManejadorErrores>();
builder.Services.AddProblemDetails();
builder.Services.AddSwaggerGen();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// En desarrollo crea/actualiza la base de datos al arrancar
if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();
    scope.ServiceProvider.GetRequiredService<FisioterapiaDbContext>().Database.Migrate();
}

app.UseExceptionHandler();
app.MapSwagger();
app.UseSwaggerUI();
app.UseCors("AllowFrontend");

app.MapControllers();

app.Run();
