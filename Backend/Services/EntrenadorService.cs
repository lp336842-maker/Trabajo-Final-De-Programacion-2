using LigaBaloncesto.Api.Models;
using LigaBaloncesto.Api.Repositories;

namespace LigaBaloncesto.Api.Services;

public interface IEntrenadorService
{
    Task<List<Entrenador>> ObtenerTodosAsync();
    Task<Entrenador> CrearAsync(Entrenador entrenador);
    Task EliminarAsync(int id);
}

public class EntrenadorService : IEntrenadorService
{
    private readonly IEntrenadorRepository _entrenadores;
    private readonly IEquipoRepository _equipos;

    public EntrenadorService(IEntrenadorRepository entrenadores, IEquipoRepository equipos)
    {
        _entrenadores = entrenadores;
        _equipos = equipos;
    }

    public Task<List<Entrenador>> ObtenerTodosAsync() => _entrenadores.GetAllAsync();

    public async Task<Entrenador> CrearAsync(Entrenador entrenador)
    {
        var equipo = await _equipos.GetByIdAsync(entrenador.EquipoId)
            ?? throw new KeyNotFoundException("El equipo indicado no existe.");

        if (equipo.Entrenador != null)
            throw new InvalidOperationException("Ese equipo ya tiene un entrenador asignado.");

        return await _entrenadores.AddAsync(entrenador);
    }

    public async Task EliminarAsync(int id)
    {
        var entrenador = await _entrenadores.GetByIdAsync(id)
            ?? throw new KeyNotFoundException("Entrenador no encontrado.");
        await _entrenadores.DeleteAsync(entrenador);
    }
}