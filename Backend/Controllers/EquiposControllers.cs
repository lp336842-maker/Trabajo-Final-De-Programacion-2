using LigaBaloncesto.Api.Models;
using LigaBaloncesto.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace LigaBaloncesto.Api.Controllers;

[ApiController]
[Route("api/equipos")]
public class EquiposController : ControllerBase
{
    private readonly IEquipoService _service;

    public EquiposController(IEquipoService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<List<Equipo>>> GetAll() =>
        Ok(await _service.ObtenerTodosAsync());

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Equipo>> GetById(int id) =>
        Ok(await _service.ObtenerPorIdAsync(id));

    [HttpPost]
    public async Task<ActionResult<Equipo>> Create(Equipo equipo)
    {
        var creado = await _service.CrearAsync(equipo);
        return CreatedAtAction(nameof(GetById), new { id = creado.Id }, creado);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, Equipo equipo)
    {
        await _service.ActualizarAsync(id, equipo);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _service.EliminarAsync(id);
        return NoContent();
    }
}