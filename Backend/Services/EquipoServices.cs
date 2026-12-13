using LigaBaloncesto.Api.Models;
using LigaBaloncesto.Api.Repositories;

namespace LigaBaloncesto.Api.Services;

public interface IEquipoService
{
    Task<List<Equipo>> ObtenerTodosAsync();
    Task<Equipo> ObtenerPorIdAsync(int id);
    Task<Equipo> CrearAsync(Equipo equipo);
    Task ActualizarAsync(int id, Equipo equipo);
    Task EliminarAsync(int id);
}

public class EquipoService : IEquipoService
{
    private readonly IEquipoRepository _equipos;
    private readonly IPosicionRepository _posiciones;

    public EquipoService(IEquipoRepository equipos, IPosicionRepository posiciones)
    {
        _equipos = equipos;
        _posiciones = posiciones;
    }

    public Task<List<Equipo>> ObtenerTodosAsync() => _equipos.GetAllAsync();

    public async Task<Equipo> ObtenerPorIdAsync(int id) =>
        await _equipos.GetByIdAsync(id)
        ?? throw new KeyNotFoundException("Equipo no encontrado.");

    public async Task<Equipo> CrearAsync(Equipo equipo)
    {
        if (string.IsNullOrWhiteSpace(equipo.Nombre))
            throw new ArgumentException("El nombre del equipo es obligatorio.");

        var existentes = await _equipos.GetAllAsync();
        if (existentes.Any(e => e.Nombre.Equals(equipo.Nombre, StringComparison.OrdinalIgnoreCase)))
            throw new InvalidOperationException("Ya existe un equipo con ese nombre.");

        var creado = await _equipos.AddAsync(equipo);

        
        await _posiciones.AddAsync(new Posicion(creado.Id));
        return creado;
    }

    public async Task ActualizarAsync(int id, Equipo datos)
    {
        var equipo = await ObtenerPorIdAsync(id);
        equipo.Nombre = datos.Nombre;
        equipo.Ciudad = datos.Ciudad;
        equipo.FechaFundacion = datos.FechaFundacion;
        equipo.Logo = datos.Logo;
        equipo.Color = datos.Color;
        equipo.Pais = datos.Pais;
        equipo.Provincia = datos.Provincia;
        equipo.Latitud = datos.Latitud;
        equipo.Longitud = datos.Longitud;
        await _equipos.UpdateAsync(equipo);
    }

    public async Task EliminarAsync(int id)
    {
        var equipo = await ObtenerPorIdAsync(id);
        await _equipos.DeleteAsync(equipo);
    }
}