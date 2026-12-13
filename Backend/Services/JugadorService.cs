using LigaBaloncesto.Api.Models;
using LigaBaloncesto.Api.Repositories;

namespace LigaBaloncesto.Api.Services;

public interface IJugadorService
{
    Task<List<Jugador>> ObtenerTodosAsync();
    Task<Jugador?> BuscarJugador(int id);
    Task<List<Jugador>> BuscarJugador(string nombre);
    Task<Jugador> CrearAsync(Jugador jugador);
    Task ActualizarAsync(int id, Jugador jugador);
    Task EliminarAsync(int id);
}

public class JugadorService : IJugadorService
{
    private readonly IJugadorRepository _jugadores;
    private readonly IEquipoRepository _equipos;

    public JugadorService(IJugadorRepository jugadores, IEquipoRepository equipos)
    {
        _jugadores = jugadores;
        _equipos = equipos;
    }

    public Task<List<Jugador>> ObtenerTodosAsync() => _jugadores.GetAllAsync();

    
    public Task<Jugador?> BuscarJugador(int id) => _jugadores.GetByIdAsync(id);

    
    public Task<List<Jugador>> BuscarJugador(string nombre) =>
        _jugadores.BuscarPorNombreAsync(nombre);

    public async Task<Jugador> CrearAsync(Jugador jugador)
    {
        await ValidarAsync(jugador);
        return await _jugadores.AddAsync(jugador);
    }

    public async Task ActualizarAsync(int id, Jugador datos)
    {
        var jugador = await _jugadores.GetByIdAsync(id)
            ?? throw new KeyNotFoundException("Jugador no encontrado.");

        datos.Id = id;
        await ValidarAsync(datos);

        jugador.Nombre = datos.Nombre;
        jugador.Apellido = datos.Apellido;
        jugador.FechaNacimiento = datos.FechaNacimiento;
        jugador.Dorsal = datos.Dorsal;
        jugador.Posicion = datos.Posicion;
        jugador.Altura = datos.Altura;
        jugador.EquipoId = datos.EquipoId;
        jugador.Foto = datos.Foto;
        await _jugadores.UpdateAsync(jugador);
    }

    public async Task EliminarAsync(int id)
    {
        var jugador = await _jugadores.GetByIdAsync(id)
            ?? throw new KeyNotFoundException("Jugador no encontrado.");
        await _jugadores.DeleteAsync(jugador);
    }

    private async Task ValidarAsync(Jugador jugador)
    {
        if (await _equipos.GetByIdAsync(jugador.EquipoId) == null)
            throw new KeyNotFoundException("El equipo indicado no existe.");

        var companeros = await _jugadores.ObtenerPorEquipoAsync(jugador.EquipoId);
        if (companeros.Any(j => j.Dorsal == jugador.Dorsal && j.Id != jugador.Id))
            throw new InvalidOperationException("Ya existe un jugador con ese dorsal en el equipo.");
    }
}