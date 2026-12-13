using ComprasService.Data;
using ComprasService.Models;
using Microsoft.EntityFrameworkCore;

namespace ComprasService.Repositories;

public class CompraRepository(ComprasDbContext context) : ICompraRepository
{
    private readonly ComprasDbContext _context = context;

    public async Task<Compra> CreateCompraAsync(Compra compra)
    {
        _context.Compras.Add(compra);
        await _context.SaveChangesAsync();

        return await _context.Compras
            .Include(c => c.Proveedor)
            .SingleAsync(c => c.Id == compra.Id);
    }

    public async Task<int> GetNextCodigoSeqAsync()
    {
        return await _context.Compras.CountAsync() + 1;
    }
}
