using LigaBaloncesto.Api.Models;
using LigaBaloncesto.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace LigaBaloncesto.Api.Controllers;

[ApiController]
[Route("api")]
public class LigaController(ILigaService service) : ControllerBase
{
    [HttpGet("estadios")]
    public async Task<IActionResult> Estadios() => Ok(await service.EstadiosAsync());

    [HttpPost("estadios")]
    public async Task<IActionResult> CrearEstadio(Estadio estadio) => Ok(await service.GuardarEstadioAsync(estadio));

    [HttpDelete("estadios/{id:int}")]
    public async Task<IActionResult> EliminarEstadio(int id)
    {
        await service.EliminarEstadioAsync(id);
        return NoContent();
    }

    [HttpGet("temporadas")]
    public async Task<IActionResult> Temporadas() => Ok(await service.TemporadasAsync());

    [HttpPost("temporadas")]
    public async Task<IActionResult> CrearTemporada(Temporada temporada) => Ok(await service.CrearTemporadaAsync(temporada));

    [HttpDelete("temporadas/{id:int}")]
    public async Task<IActionResult> EliminarTemporada(int id)
    {
        await service.EliminarTemporadaAsync(id);
        return NoContent();
    }

    [HttpDelete("liga")]
    public async Task<IActionResult> EliminarLiga()
    {
        await service.EliminarLigaAsync();
        return NoContent();
    }
}
