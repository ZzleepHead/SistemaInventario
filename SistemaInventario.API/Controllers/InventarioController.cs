using Microsoft.AspNetCore.Mvc;
using SistemaInventario.API.Interfaces;

namespace SistemaInventario.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class InventarioController : ControllerBase
{
    private readonly IInventarioService _service;
    public InventarioController(IInventarioService service) => _service = service;

    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public IActionResult Listar(
        [FromQuery] string? codigo,
        [FromQuery] string? descripcion,
        [FromQuery] int? idUbicacion,
        [FromQuery] int? idEstado)
    {
        var result = _service.Listar(codigo, descripcion, idUbicacion, idEstado);
        return Ok(result);
    }
}
