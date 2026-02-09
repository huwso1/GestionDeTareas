using GestionDeTareas.Context;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
var builder = WebApplication.CreateBuilder(args);

//Configurar DataContext






// Añadir contexto
string ConnectionName = "GestionDeTareasDatabase";
string connectionString = builder.Configuration.GetConnectionString(ConnectionName);
builder.Services.AddDbContext<GestionDeTareasContext>(options =>
    options.UseSqlServer(connectionString)
);




// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
