using ComprasService.Dtos.Compras;
using ComprasService.Services;
using Microsoft.AspNetCore.Mvc;

namespace ComprasService.Controllers;

[ApiController]
[Route("api/compras")]
public class ComprasController(IComprasService comprasService) : ControllerBase
{
    private readonly IComprasService _comprasService = comprasService;

    [HttpPost]
    public async Task<ActionResult<CompraResponse>> CreateCompra([FromBody] CreateCompraRequest request)
    {
        var created = await _comprasService.CreateCompraAsync(request);
        return StatusCode(StatusCodes.Status201Created, created);
    }
}
