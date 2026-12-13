using LigaBaloncesto.Api.Data;
using LigaBaloncesto.Api.Models;
using LigaBaloncesto.Api.Repositories;
using Microsoft.EntityFrameworkCore;

namespace LigaBaloncesto.Api.Services;

public interface ILigaService
{
    Task<List<Estadio>> EstadiosAsync();
    Task<Estadio> GuardarEstadioAsync(Estadio estadio);
    Task EliminarEstadioAsync(int id);
    Task<List<Temporada>> TemporadasAsync();
    Task<Temporada> CrearTemporadaAsync(Temporada temporada);
    Task EliminarTemporadaAsync(int id);
    Task EliminarLigaAsync();
}

public class LigaService(LigaDbContext context, IRepository<Estadio> estadios,
                         IRepository<Temporada> temporadas) : ILigaService
{
    public Task<List<Estadio>> EstadiosAsync() => estadios.GetAllAsync();

    public async Task<Estadio> GuardarEstadioAsync(Estadio estadio)
    {
        if (estadio.Capacidad <= 0)
            throw new ArgumentException("La capacidad debe ser mayor que cero.");
        estadio.Id = 0;
        return await estadios.AddAsync(estadio);
    }

    public async Task EliminarEstadioAsync(int id) =>
        await estadios.DeleteAsync(await estadios.GetByIdAsync(id)
            ?? throw new KeyNotFoundException("Estadio no encontrado."));

    public Task<List<Temporada>> TemporadasAsync() =>
        context.Temporadas.Include(t => t.Equipo).ToListAsync();

    public async Task<Temporada> CrearTemporadaAsync(Temporada t)
    {
        if (t.Ganados < 0 || t.Perdidos < 0 || t.Ganados + t.Perdidos > 90)
            throw new ArgumentException("Una temporada tiene como máximo 90 juegos.");
        if (!await context.Equipos.AnyAsync(e => e.Id == t.EquipoId))
            throw new KeyNotFoundException("Equipo no encontrado.");
        if (await context.Temporadas.AnyAsync(x => x.Anio == t.Anio && x.EquipoId == t.EquipoId))
            throw new InvalidOperationException("Ese equipo ya tiene récord en esa temporada.");
        if (t.Campeon && await context.Temporadas.AnyAsync(x => x.Anio == t.Anio && x.Campeon))
            throw new InvalidOperationException("Esa temporada ya tiene un campeón.");
        t.Id = 0;
        t.Equipo = null;
        return await temporadas.AddAsync(t);
    }

    public async Task EliminarTemporadaAsync(int id) =>
        await temporadas.DeleteAsync(await temporadas.GetByIdAsync(id)
            ?? throw new KeyNotFoundException("Récord no encontrado."));

    public async Task EliminarLigaAsync()
    {
        await using var transaccion = await context.Database.BeginTransactionAsync();
        await context.Partidos.ExecuteDeleteAsync();
        await context.Equipos.ExecuteDeleteAsync();
        await context.Estadios.ExecuteDeleteAsync();
        await transaccion.CommitAsync();
    }
}
