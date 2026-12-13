using ComprasService.Dtos.Compras;

namespace ComprasService.Clients;

public interface IInventoryClient
{
    Task IncrementarStockAsync(IEnumerable<DetalleCompraRequest> detalles, CancellationToken cancellationToken = default);
}
