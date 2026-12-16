# HospitalAPI

API REST para la gestión hospitalaria, construida con ASP.NET Core y Clean Architecture. Es un proyecto de práctica y portafolio **en desarrollo**: por ahora incluye los módulos de pacientes, especialidades y médicos.

## Tecnologías

- C# y .NET 9
- ASP.NET Core Web API
- Entity Framework Core 9 con SQL Server
- xUnit y Moq para pruebas unitarias

## Arquitectura

El proyecto sigue Clean Architecture. Las dependencias apuntan hacia el centro:

```text
src/
├── HospitalAPI.Domain          Entidades y enumeraciones (no depende de nada)
├── HospitalAPI.Application     DTOs, interfaces, servicios y excepciones
├── HospitalAPI.Infrastructure  DbContext, migraciones y repositorios (EF Core)
└── HospitalAPI.API             Controladores y configuración de la aplicación
tests/
├── HospitalAPI.UnitTests
└── HospitalAPI.IntegrationTests
```

## Estado actual

- [x] Módulo de pacientes
- [x] Módulo de especialidades
- [x] Módulo de médicos, con relación a especialidades
- [x] Persistencia con EF Core y migraciones
- [x] Manejo global de errores con respuestas estándar (400, 404, 409)
- [x] Validaciones de datos en los servicios
- [x] Pruebas unitarias de los tres servicios
- [ ] Pruebas de integración
- [ ] Autenticación y autorización con JWT
- [ ] Módulo de citas médicas

## Endpoints

Los tres módulos siguen el mismo patrón. Todos los listados muestran solo los registros activos, salvo que se indique `?soloActivos=false`.

| Método | Ruta                    | Descripción                                      |
|--------|-------------------------|--------------------------------------------------|
| GET    | `/api/pacientes`        | Lista pacientes                                  |
| GET    | `/api/pacientes/{id}`   | Consulta un paciente                             |
| POST   | `/api/pacientes`        | Registra un paciente                             |
| PUT    | `/api/pacientes/{id}`   | Actualiza un paciente                            |
| DELETE | `/api/pacientes/{id}`   | Desactiva un paciente (no se borra)              |
| GET    | `/api/especialidades`        | Lista especialidades                        |
| GET    | `/api/especialidades/{id}`   | Consulta una especialidad                   |
| POST   | `/api/especialidades`        | Registra una especialidad                   |
| PUT    | `/api/especialidades/{id}`   | Actualiza una especialidad                  |
| DELETE | `/api/especialidades/{id}`   | Desactiva una especialidad                  |
| GET    | `/api/medicos`          | Lista médicos (`?especialidadId=1` para filtrar) |
| GET    | `/api/medicos/{id}`     | Consulta un médico, con el nombre de su especialidad |
| POST   | `/api/medicos`          | Registra un médico                               |
| PUT    | `/api/medicos/{id}`     | Actualiza un médico                              |
| DELETE | `/api/medicos/{id}`     | Desactiva un médico (no se borra)                |

## Reglas principales

- La cédula tiene 11 dígitos. Se aceptan guiones, que se eliminan al guardar. No puede repetirse entre pacientes ni entre médicos, y no se puede modificar después de registrada.
- El nombre de una especialidad y el exequátur de un médico son únicos.
- Un médico solo puede asignarse a una especialidad que exista y esté activa.
- No se puede desactivar una especialidad que tenga médicos activos asignados (responde 409).
- Los registros no se borran: se desactivan, para conservar el historial.
- Los errores se devuelven con un formato estándar: 400 por datos inválidos, 404 si el recurso no existe y 409 por duplicados.

## Cómo ejecutarlo

Requisitos: SDK de .NET 9, SQL Server (o SQL Server Express) y la herramienta `dotnet-ef`.

1. Clona el repositorio y entra en la carpeta.
2. Ajusta la cadena de conexión `DefaultConnection` en `src/HospitalAPI.API/appsettings.json` si tu instancia de SQL Server no es `.\SQLEXPRESS`.
3. Crea la base de datos:

```cmd
dotnet ef database update --project src\HospitalAPI.Infrastructure --startup-project src\HospitalAPI.API
```

4. Arranca la API:

```cmd
dotnet run --project src\HospitalAPI.API
```

5. Ejecuta las pruebas:

```cmd
dotnet test hospitalapi.sln
```

## Aviso

Es un proyecto de aprendizaje. Debe usarse únicamente con datos ficticios, nunca con datos reales de pacientes.
