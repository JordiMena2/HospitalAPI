# HospitalAPI

API REST para la gestión hospitalaria, construida con ASP.NET Core y Clean Architecture. Es un proyecto de práctica y portafolio **en desarrollo**: por ahora incluye el módulo de pacientes.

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

- [x] Módulo de pacientes: listar, consultar, crear, actualizar y desactivar
- [x] Persistencia con EF Core y migraciones
- [x] Manejo global de errores con respuestas estándar (400, 404, 409)
- [x] Pruebas unitarias del servicio de pacientes
- [ ] Validaciones más completas
- [ ] Pruebas de integración
- [ ] Autenticación y autorización con JWT
- [ ] Módulos de médicos, especialidades y citas

## Endpoints

| Método | Ruta                    | Descripción                                 |
|--------|-------------------------|---------------------------------------------|
| GET    | `/api/pacientes`        | Lista pacientes (`?soloActivos=false` para incluir inactivos) |
| GET    | `/api/pacientes/{id}`   | Consulta un paciente                        |
| POST   | `/api/pacientes`        | Registra un paciente                        |
| PUT    | `/api/pacientes/{id}`   | Actualiza los datos de un paciente          |
| DELETE | `/api/pacientes/{id}`   | Desactiva un paciente (no se borra)         |

Reglas principales: la cédula tiene 11 dígitos (se aceptan guiones, que se eliminan al guardar) y no puede repetirse.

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