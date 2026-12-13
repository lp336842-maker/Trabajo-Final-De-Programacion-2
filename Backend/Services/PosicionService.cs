using LigaBaloncesto.Api.Models;
using LigaBaloncesto.Api.Repositories;

namespace LigaBaloncesto.Api.Services;

public interface IPosicionService
{
    Task<List<Posicion>> ObtenerTablaAsync();
}

public class PosicionService : IPosicionService
{
    private readonly IPosicionRepository _posiciones;

    public PosicionService(IPosicionRepository posiciones)
    {
        _posiciones = posiciones;
    }

    public Task<List<Posicion>> ObtenerTablaAsync() => _posiciones.ObtenerTablaAsync();
}