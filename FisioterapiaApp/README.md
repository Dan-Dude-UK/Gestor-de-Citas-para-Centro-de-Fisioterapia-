# Gestor de Citas para Centro de Fisioterapia

API REST en .NET 9, Entity Framework Core 9, SQL Server y Swagger para administrar pacientes, terapeutas y sesiones.

## Cómo ejecutarlo
1. Abre `Fisioterapia.sln` en Visual Studio 2022.
2. Si tu servidor no es `MSI\SQLEXPRESS`, cambia la cadena de conexión en `Fisioterapia.Api/appsettings.json`
   (y en `Fisioterapia.Infrastructure/Context/FisioterapiaDbContextFactory.cs` si usas los comandos de migraciones).
3. Elige `Fisioterapia.Api` como proyecto de inicio y pulsa F5.
4. La base de datos `FisioterapiaDB` se crea sola con datos de ejemplo y se abre Swagger en http://localhost:5140/swagger.

Si prefieres crear la base a mano, ejecuta `BaseDeDatos.sql` en SQL Server Management Studio.

## Arquitectura
| Capa | Contenido |
|---|---|
| Domain | Clases del negocio: `Paciente`, `Terapeuta`, `Cita`, `Terapia`, `Horario`, `Tratamiento`, `Pago` |
| Application | DTOs, interfaces, servicios y reglas de negocio |
| Infrastructure | DbContext, modelos (tablas), repositorios y migraciones |
| Api | Controladores, manejo de errores y configuración |

Flujo de una petición: `Controller → Service → Repository → DbContext → SQL Server`.

Conceptos que puedes explicar en la defensa: herencia (`BasePersona`), clases genéricas
(`Repository`, `CrudServices`, `CrudController`, que evitan repetir el CRUD), inyección de dependencias,
interfaces, DTOs y manejo de excepciones.

## Base de datos

```mermaid
erDiagram
    PACIENTE ||--o{ CITA : agenda
    TERAPEUTA ||--o{ CITA : atiende
    TERAPIA ||--o{ CITA : se_aplica
    TERAPEUTA ||--o{ HORARIO : tiene
    PACIENTE ||--o{ TRATAMIENTO : recibe
    TERAPEUTA ||--o{ TRATAMIENTO : dirige
    TRATAMIENTO |o--o{ CITA : agrupa
    CITA ||--o{ PAGO : se_paga
```

## Reglas del negocio
- La cita debe caer dentro del horario del terapeuta.
- Ni el terapeuta ni el paciente pueden tener dos citas que se crucen.
- La duración y el costo salen de la terapia elegida.
- Un tratamiento no admite más citas que su total de sesiones.
- Una cita admite abonos, sin pasar de su costo.
- Solo una cita programada puede editarse, completarse, cancelarse o marcarse como inasistencia.
- Pacientes, terapeutas y terapias se desactivan en vez de borrarse, para conservar el historial.

## Demostración sugerida (en Swagger)
1. `GET /api/Terapeuta`, `/api/Terapia` y `/api/Horario` para ver los datos de ejemplo.
2. `POST /api/Cita` (el 11/01/2027 es lunes):
   ```json
   { "pacienteId": 1, "terapeutaId": 1, "terapiaId": 1, "fechaHora": "2027-01-11T09:00:00", "notas": "Primera sesión" }
   ```
3. Repite el mismo `POST`: responde **409** por cruce de horario.
4. `POST /api/Pago` (usa el `id` que devolvió la cita):
   ```json
   { "citaId": 1, "monto": 1000, "metodo": "Tarjeta" }
   ```
5. `GET /api/Pago/saldo/1`: quedan 500 pendientes.
6. `GET /api/Cita/agenda?terapeutaId=1&fecha=2027-01-11`.
