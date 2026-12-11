using Repuestos.Application.Contract;
using Repuestos.Application.Services;
using Repuestos.Domain.Repository;
using Repuestos.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Repuestos.Infrastructure.Context;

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
builder.Services.AddScoped<IClienteRepository, ClienteRepository>();
builder.Services.AddScoped<IVentaRepository, VentaRepository>();
builder.Services.AddScoped<IClienteService, ClienteService>();
builder.Services.AddScoped<IVentaService, VentaService>();
builder.Services.AddCors(options => options.AddDefaultPolicy(policy =>
    policy.WithOrigins("http://localhost:5500", "http://127.0.0.1:5500").AllowAnyHeader().AllowAnyMethod()));
var app = builder.Build();
app.UseMiddleware<Repuestos.API.Middleware.ErroresMiddleware>();
app.UseCors();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.MapGet("/api/salud", () => Results.Ok(new { estado = "API disponible" }));

app.UseAuthorization();

app.MapControllers();

app.Run();