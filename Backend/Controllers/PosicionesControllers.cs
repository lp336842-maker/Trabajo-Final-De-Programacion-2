using LigaBaloncesto.Api.Models;
using LigaBaloncesto.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace LigaBaloncesto.Api.Controllers;

[ApiController]
[Route("api/posiciones")]
public class PosicionesController : ControllerBase
{
    private readonly IPosicionService _service;

    public PosicionesController(IPosicionService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<List<Posicion>>> GetTabla() =>
        Ok(await _service.ObtenerTablaAsync());
}