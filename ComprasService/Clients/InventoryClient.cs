using System.Net.Http.Json;
using ComprasService.Dtos.Compras;
using ComprasService.Exceptions;

namespace ComprasService.Clients;

public class InventoryClient(HttpClient httpClient) : IInventoryClient
{
    private readonly HttpClient _httpClient = httpClient;

    public async Task IncrementarStockAsync(
        IEnumerable<DetalleCompraRequest> detalles,
        CancellationToken cancellationToken = default)
    {
        var request = new EntradaInventarioRequest
        {
            Items = detalles.Select(detalle => new EntradaInventarioItem
            {
                ProductoId = detalle.ProductoId,
                AlmacenId = detalle.AlmacenId,
                Cantidad = detalle.Cantidad
            }).ToList()
        };

        using var response = await _httpClient.PostAsJsonAsync(
            "api/inventarios/entradas",
            request,
            cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            var body = await response.Content.ReadAsStringAsync(cancellationToken);
            throw new ExternalServiceException(
                $"No se pudo actualizar el inventario ({(int)response.StatusCode}): {body}");
        }
    }
}
