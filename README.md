# CiberElectrik MVC

Aplicación web de gestión para **CiberElectrik**, desarrollada con **ASP.NET Core MVC (.NET 9)**, **Entity Framework Core** y **SQL Server**. Proyecto académico del curso Desarrollo de Aplicaciones Avanzado (ISIL, 2026).

## Funcionalidades

- Inicio de sesión con control de sesión mediante un filtro (`SesionFilter`).
- 10 mantenimientos CRUD: Categoría, Cliente, Distrito, Empleado, Estado civil, Marca, Producto, Rol, Sexo y Tipo de documento.
- Paginación en los listados.
- Interfaz con Bootstrap.

## Tecnologías

| Capa | Tecnología |
|------|-----------|
| Backend | C#, ASP.NET Core MVC (.NET 9) |
| Acceso a datos | Entity Framework Core 9 (SQL Server) |
| Base de datos | SQL Server (`bdciberelectrikapi20262`) |
| Frontend | Razor Views, HTML5, CSS3, Bootstrap |
| Herramientas | Visual Studio, Git, GitHub |

## Estructura

    CiberElectrikMVC/
    ├── Controllers/   Un controlador por mantenimiento, más Login y Home
    ├── Models/        Entidades y view models
    ├── Data/          ApplicationDbContext (EF Core)
    ├── Filters/       SesionFilter (control de sesión)
    ├── Views/         Vistas Razor
    └── wwwroot/       Archivos estáticos

## Cómo ejecutarlo

1. Requisitos: .NET 9 SDK y SQL Server (o SQL Server Express).
2. Clona el repositorio: `git clone https://github.com/Ing-DiegoSalva/CiberElectrik-MVC.git`
3. Crea la base de datos `bdciberelectrikapi20262` en tu SQL Server.
4. Ajusta la cadena de conexión `cn` en `CiberElectrikMVC/appsettings.json` con el nombre de tu servidor.
5. Ejecuta: `cd CiberElectrikMVC` y luego `dotnet run`.

## Autor

**Diego Salva** — Egresado de Desarrollo de Sistemas de Información (ISIL).
[GitHub](https://github.com/Ing-DiegoSalva)
