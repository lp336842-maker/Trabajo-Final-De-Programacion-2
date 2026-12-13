using LigaBaloncesto.Api.Models;
using LigaBaloncesto.Api.Repositories;

namespace LigaBaloncesto.Api.Services;

public interface IPartidoService
{
    Task<List<Partido>> ObtenerCalendarioAsync();
    Task<List<Partido>> ObtenerPorEquipoAsync(int equipoId);
    Task<Partido> ProgramarAsync(DateTime fecha, string sede, int localId, int visitanteId);
    Task<Partido> RegistrarResultadoAsync(int partidoId, int puntosLocal, int puntosVisitante);
    Task<Partido> RegistrarResultadoAsync(int partidoId, Resultado resultado);
}

public class PartidoService : IPartidoService
{
    private readonly IPartidoRepository _partidos;
    private readonly IEquipoRepository _equipos;
    private readonly IPosicionRepository _posiciones;

    public PartidoService(IPartidoRepository partidos, IEquipoRepository equipos,
                          IPosicionRepository posiciones)
    {
        _partidos = partidos;
        _equipos = equipos;
        _posiciones = posiciones;
    }

    public Task<List<Partido>> ObtenerCalendarioAsync() => _partidos.GetAllAsync();

    public Task<List<Partido>> ObtenerPorEquipoAsync(int equipoId) =>
        _partidos.ObtenerPorEquipoAsync(equipoId);

    public async Task<Partido> ProgramarAsync(DateTime fecha, string sede, int localId, int visitanteId)
    {
        if (await _equipos.GetByIdAsync(localId) == null ||
            await _equipos.GetByIdAsync(visitanteId) == null)
            throw new KeyNotFoundException("Uno de los equipos no existe.");

        
        var calendario = await _partidos.GetAllAsync();
        foreach (var id in new[] { localId, visitanteId })
            if (calendario.Count(p => p.Fecha.Year == fecha.Year &&
                    (p.EquipoLocalId == id || p.EquipoVisitanteId == id)) >= 90)
                throw new InvalidOperationException("Un equipo ya alcanzó los 90 juegos de la temporada.");

        var partido = new Partido(fecha, sede, localId, visitanteId);
        return await _partidos.AddAsync(partido);
    }

   
    public Task<Partido> RegistrarResultadoAsync(int partidoId, int puntosLocal, int puntosVisitante) =>
        RegistrarResultadoAsync(partidoId, new Resultado(puntosLocal, puntosVisitante));

    
    public async Task<Partido> RegistrarResultadoAsync(int partidoId, Resultado resultado)
    {
        var partido = await _partidos.GetByIdAsync(partidoId)
            ?? throw new KeyNotFoundException("Partido no encontrado.");

        if (resultado.PuntosLocal == resultado.PuntosVisitante)
            throw new ArgumentException("En baloncesto no puede haber empate.");

        partido.RegistrarResultado(resultado);
        await _partidos.UpdateAsync(partido);

        await ActualizarPosicionAsync(partido.EquipoLocalId, resultado.PuntosLocal, resultado.PuntosVisitante);
        await ActualizarPosicionAsync(partido.EquipoVisitanteId, resultado.PuntosVisitante, resultado.PuntosLocal);

        return partido;
    }

    private async Task ActualizarPosicionAsync(int equipoId, int aFavor, int enContra)
    {
        var posicion = await _posiciones.ObtenerPorEquipoAsync(equipoId);
        if (posicion == null)
        {
            posicion = await _posiciones.AddAsync(new Posicion(equipoId));
        }

        posicion.ActualizarConResultado(aFavor, enContra);
        await _posiciones.UpdateAsync(posicion);
    }
}