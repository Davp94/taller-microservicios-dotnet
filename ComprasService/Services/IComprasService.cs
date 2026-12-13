using ComprasService.Dtos.Compras;

namespace ComprasService.Services;

public interface IComprasService
{
    Task<CompraResponse> CreateCompraAsync(CreateCompraRequest request);
}
