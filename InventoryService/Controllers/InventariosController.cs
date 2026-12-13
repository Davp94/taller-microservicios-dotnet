using InventoryService.Dtos.Inventario;
using InventoryService.Services;
using Microsoft.AspNetCore.Mvc;

namespace InventoryService.Controllers;

[ApiController]
[Route("api/inventarios")]
public class InventariosController(IInventarioService inventarioService) : ControllerBase
{
    private readonly IInventarioService _inventarioService = inventarioService;

    [HttpPost("entradas")]
    public async Task<ActionResult<IReadOnlyList<InventarioResponse>>> RegistrarEntrada(
        [FromBody] EntradaInventarioRequest request)
    {
        var inventarios = await _inventarioService.RegistrarEntradaAsync(request);
        return Ok(inventarios);
    }
}
