# API De gestión de Empleados - .NET 10.0 / SQL Server

Este proyecto es una API RESTful desarrollada en .NET 10.0 que permite gestionar empleados en una base de datos SQL Server. La API proporciona funcionalidades para crear, leer, actualizar y eliminar registros de empleados.


----

## Requisitos Previos

- ASP.NET Core 10 Web API
- Entity Framework Core
- SQL Server (Express, LocalDB)
- Swagger / OpenAPI
- C#
- REST

##Antes de ejecutar el proyecto, asegúrate de tener instalado:

- .NET SDK 10
- SQL Server (Express, Developer o LocalDB)
- Visual Studio 2022 o superior / Visual Studio Code

## Editar AppSettings.json para configurar la cadena de conexión a SQL Server:

"ConnectionStrings": {
  "DefaultConnection": "Server=localhost;Database=TuBase;User Id=sa;Password=TuPassword;TrustServerCertificate=True;"
}



## Ejecutar migraciones de Entity Framework Core
Para crear la base de datos y las tablas necesarias, ejecuta las migraciones de Entity Framework Core utilizando el siguiente comando en la consola del Administrador de Paquetes:
PM> Update-Database

## Estructura del proyecto:
- Controllers/
  - EmpleadoController.cs
- Models/
  - Empleado.cs
- Context/
  - AppDbContext.cs
- Program.cs
- appsettings.json

## Endpoints de la API
- GET /api/empleados: Obtener todos los empleados
- GET /api/empleados/{id}: Obtener un empleado por ID
- POST /api/empleados: Crear un nuevo empleado
- PUT /api/empleados/{id}: Actualizar un empleado existente
- DELETE /api/empleados/{id}: Eliminar un empleado

## Ejecutar la API
1. Abre el proyecto en Visual Studio o Visual Studio Code.
2. Restaura los paquetes NuGet.
3. Ejecuta la aplicación (F5 en Visual Studio o `dotnet run` en la terminal).
