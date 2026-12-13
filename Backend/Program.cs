using LigaBaloncesto.Api.Data;
using LigaBaloncesto.Api.Middleware;
using Microsoft.EntityFrameworkCore;
using LigaBaloncesto.Api.Repositories;
using LigaBaloncesto.Api.Services;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();

builder.Services.AddCors(o => o.AddPolicy("Frontend", p => p
    .WithOrigins("http://localhost:5500", "http://127.0.0.1:5500")
    .AllowAnyHeader()
    .AllowAnyMethod()));

builder.Services.AddDbContext<LigaDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IEquipoRepository, EquipoRepository>();
builder.Services.AddScoped<IJugadorRepository, JugadorRepository>();
builder.Services.AddScoped<IEntrenadorRepository, EntrenadorRepository>();
builder.Services.AddScoped<IPartidoRepository, PartidoRepository>();
builder.Services.AddScoped<IPosicionRepository, PosicionRepository>();

builder.Services.AddScoped<IEquipoService, EquipoService>();
builder.Services.AddScoped<IJugadorService, JugadorService>();
builder.Services.AddScoped<IEntrenadorService, EntrenadorService>();
builder.Services.AddScoped<IPartidoService, PartidoService>();
builder.Services.AddScoped<IPosicionService, PosicionService>();

builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
builder.Services.AddScoped<ILigaService, LigaService>();

var app = builder.Build();

app.UseMiddleware<ManejadorErrores>();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

if (!app.Environment.IsDevelopment())
    app.UseHttpsRedirection();

app.UseCors("Frontend");

app.UseAuthorization();

app.MapControllers();

app.Run();