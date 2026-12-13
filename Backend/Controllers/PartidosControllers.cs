using LigaBaloncesto.Api.Models;
using LigaBaloncesto.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace LigaBaloncesto.Api.Controllers;

public record ProgramarPartidoRequest(DateTime Fecha, string Sede, int EquipoLocalId, int EquipoVisitanteId);

public record ResultadoRequest(int PuntosLocal, int PuntosVisitante);

[ApiController]
[Route("api/partidos")]
public class PartidosController : ControllerBase
{
    private readonly IPartidoService _service;

    public PartidosController(IPartidoService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<List<Partido>>> GetCalendario() =>
        Ok(await _service.ObtenerCalendarioAsync());

    [HttpGet("equipo/{equipoId:int}")]
    public async Task<ActionResult<List<Partido>>> GetPorEquipo(int equipoId) =>
        Ok(await _service.ObtenerPorEquipoAsync(equipoId));

    [HttpPost]
    public async Task<ActionResult<Partido>> Programar(ProgramarPartidoRequest request)
    {
        var partido = await _service.ProgramarAsync(
            request.Fecha, request.Sede, request.EquipoLocalId, request.EquipoVisitanteId);
        return Created($"api/partidos/{partido.Id}", partido);
    }

    [HttpPost("{id:int}/resultado")]
    public async Task<ActionResult<Partido>> RegistrarResultado(int id, ResultadoRequest request) =>
        Ok(await _service.RegistrarResultadoAsync(id, request.PuntosLocal, request.PuntosVisitante));
}