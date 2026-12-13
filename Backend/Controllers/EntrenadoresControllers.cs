using LigaBaloncesto.Api.Models;
using LigaBaloncesto.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace LigaBaloncesto.Api.Controllers;

[ApiController]
[Route("api/entrenadores")]
public class EntrenadoresController : ControllerBase
{
    private readonly IEntrenadorService _service;

    public EntrenadoresController(IEntrenadorService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<List<Entrenador>>> GetAll() =>
        Ok(await _service.ObtenerTodosAsync());

    [HttpPost]
    public async Task<ActionResult<Entrenador>> Create(Entrenador entrenador)
    {
        var creado = await _service.CrearAsync(entrenador);
        return Created($"api/entrenadores/{creado.Id}", creado);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _service.EliminarAsync(id);
        return NoContent();
    }
}