using InventoryService.Dtos.Inventario;

namespace InventoryService.Services;

public interface IInventarioService
{
    Task<IReadOnlyList<InventarioResponse>> RegistrarEntradaAsync(EntradaInventarioRequest request);
}
