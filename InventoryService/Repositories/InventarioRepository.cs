using InventoryService.Data;
using InventoryService.Models;
using Microsoft.EntityFrameworkCore;

namespace InventoryService.Repositories;

public class InventarioRepository(InventoryDbContext context) : IInventarioRepository
{
    private readonly InventoryDbContext _context = context;

    public async Task<Almacen?> GetAlmacenAsync(int id)
    {
        return await _context.Almacenes.FindAsync(id);
    }

    public async Task<Inventario?> GetByProductoAndAlmacenAsync(int productoId, int almacenId)
    {
        return await _context.Inventarios
            .FirstOrDefaultAsync(i => i.ProductoId == productoId && i.AlmacenId == almacenId);
    }

    public async Task AddAsync(Inventario inventario)
    {
        await _context.Inventarios.AddAsync(inventario);
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}
