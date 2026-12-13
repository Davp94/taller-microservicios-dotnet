using ComprasService.Data;
using ComprasService.Models;
using Microsoft.EntityFrameworkCore;

namespace ComprasService.Repositories;

public class ProveedorRepository(ComprasDbContext context) : IProveedorRepository
{
    private readonly ComprasDbContext _context = context;

    public async Task<Proveedor?> GetByIdAsync(int id)
    {
        return await _context.Proveedores.FirstOrDefaultAsync(p => p.Id == id);
    }
}
