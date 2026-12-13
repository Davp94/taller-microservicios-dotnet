using InventoryService.Models;

namespace InventoryService.Repositories;

public interface IInventarioRepository
{
    Task<Almacen?> GetAlmacenAsync(int id);
    Task<Inventario?> GetByProductoAndAlmacenAsync(int productoId, int almacenId);
    Task AddAsync(Inventario inventario);
    Task SaveChangesAsync();
}
