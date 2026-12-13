using LigaBaloncesto.Api.Models;
using LigaBaloncesto.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace LigaBaloncesto.Api.Controllers;

[ApiController]
[Route("api/jugadores")]
public class JugadoresController : ControllerBase
{
    private readonly IJugadorService _service;

    public JugadoresController(IJugadorService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<List<Jugador>>> GetAll() =>
        Ok(await _service.ObtenerTodosAsync());

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Jugador>> GetById(int id)
    {
        var jugador = await _service.BuscarJugador(id);
        if (jugador == null) return NotFound(new { error = "Jugador no encontrado." });
        return Ok(jugador);
    }

    [HttpGet("buscar")]
    public async Task<ActionResult<List<Jugador>>> Buscar([FromQuery] string nombre) =>
        Ok(await _service.BuscarJugador(nombre));

    [HttpPost]
    public async Task<ActionResult<Jugador>> Create(Jugador jugador)
    {
        var creado = await _service.CrearAsync(jugador);
        return CreatedAtAction(nameof(GetById), new { id = creado.Id }, creado);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, Jugador jugador)
    {
        await _service.ActualizarAsync(id, jugador);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _service.EliminarAsync(id);
        return NoContent();
    }
}