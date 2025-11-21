using Microsoft.EntityFrameworkCore;
using WebAppiMonterrosales.Context;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
//Crear variable para la cadena de conexion
var connectionString = builder.Configuration.GetConnectionString("Connection");
//registrar servicio para la conexion
builder.Services.AddDbContext<AppDbContext>
    (
    options => options.UseSqlServer(connectionString)
    );

builder.Services.AddControllers();

// 1. AÑADE el servicio Swagger
builder.Services.AddSwaggerGen(); // <--- NUEVA LÍNEA

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    // 2. AÑADE el middleware de Swagger UI
    app.UseSwagger();           // <--- NUEVA LÍNEA
    app.UseSwaggerUI();         // <--- NUEVA LÍNEA

}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();