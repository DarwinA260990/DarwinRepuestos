using Repuestos.Application.Contract;
using Repuestos.Application.Services;
using Repuestos.Domain.Repository;
using Repuestos.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Repuestos.API.Data;

var builder = WebApplication.CreateBuilder(args);

// Registrar los Controllers.
builder.Services.AddControllers();

// Registrar la documentación OpenAPI.
builder.Services.AddOpenApi();

// Registrar el contexto y la conexión con SQL Server.
builder.Services.AddDbContext<DataContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")
    ));

builder.Services.AddScoped<IMarcaRepository, MarcaRepository>();
builder.Services.AddScoped<IRepuestoRepository, RepuestoRepository>();
builder.Services.AddScoped<IMarcaService, MarcaService>();
builder.Services.AddScoped<IRepuestoService, RepuestoService>();
var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();