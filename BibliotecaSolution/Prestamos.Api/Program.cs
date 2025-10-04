using Prestamos.Domain.Interfaces; // Para la interfaz
using Prestamos.Application.Services; // Para la implementación

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

// Configuración de la Inyección de Dependencia:
// Mapeamos el contrato (Interfaz) a la implementación (Clase de Servicio)
builder.Services.AddScoped<IPrestamoService, PrestamoService>();

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// app.UseHttpsRedirection(); // Se comenta para facilitar pruebas locales sin SSL

app.UseAuthorization();

app.MapControllers();

app.Run();
