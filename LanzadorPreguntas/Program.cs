using System.ComponentModel;
using LanzadorPreguntas.Services;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddHttpClient();


builder.Services.AddScoped<IaApiService>();

builder.Services.AddSingleton<PreguntasStateService>();

builder.Services.AddHostedService<PreguntasBackgroundService>();



// 2. Configuración del Middleware (Pipeline de Peticiones)
// Aquí defines el orden en que las peticiones HTTP serán procesadas.
var app = builder.Build();

// Configuración de Swagger: Solo en entorno de desarrollo
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Usa el middleware de CORS que definiste arriba
app.UseCors("AllowAll");

app.UseAuthorization();

// Mapea los controladores a las rutas de tu API
app.MapControllers();

app.Run(); // Inicia la aplicación
