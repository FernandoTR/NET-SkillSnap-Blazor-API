# SkillSnap

## Descripción
SkillSnap es un portfolio y tracker de proyectos y habilidades. Permite gestionar usuarios, proyectos y skills con autenticación segura y un front-end Blazor interactivo.

## Características
- Registro y login con JWT
- Roles y autorización de usuarios
- CRUD de proyectos y skills
- Caching en la API (IMemoryCache)
- Estado persistente en Blazor (UserSessionService)
- Optimización de queries EF Core (.AsNoTracking(), .Include())

## Arquitectura
- **SkillSnap.Api** ? Web API + EF Core + Identity
- **SkillSnap.Client** ? Blazor WebAssembly
- **SkillSnap.Shared** ? Modelos compartidos (`Project`, `Skill`, `PortfolioUser`)

## Flujo de uso
1. Registrar un usuario en `/register`.
2. Login en `/login` y obtener token JWT.
3. Acceder a rutas protegidas y administrar proyectos/skills.
4. Logout para finalizar sesión.

## Herramientas y librerías
- .NET 8
- Blazor WebAssembly
- EF Core + SQLite
- ASP.NET Identity
- IMemoryCache

## Proceso de desarrollo
- Uso de Microsoft Copilot para generar y optimizar código.
- Pruebas con REST Client (`SkillSnap.Api.http`).

## Mejoras futuras
- Roles más granulares (Admin/User/Editor)
- Validación de formularios más robusta
- Gestión de imágenes reales en proyectos

## Autor
Fernando – Curso Desarrollador Fullstack .NET
