using InventoryService.Data;
using InventoryService.Dtos.Inventario;
using InventoryService.Exceptions;
using InventoryService.Models;
using InventoryService.Repositories;

namespace InventoryService.Services;

public class InventarioService(
    IInventarioRepository inventarioRepository,
    InventoryDbContext context) : IInventarioService
{
    private readonly IInventarioRepository _inventarioRepository = inventarioRepository;
    private readonly InventoryDbContext _context = context;

    public async Task<IReadOnlyList<InventarioResponse>> RegistrarEntradaAsync(EntradaInventarioRequest request)
    {
        if (request.Items == null || request.Items.Count == 0)
        {
            throw new BusinessRuleException("La entrada de inventario debe incluir al menos un producto.");
        }

        if (request.Items.Any(item => item.Cantidad <= 0))
        {
            throw new BusinessRuleException("Las cantidades de inventario deben ser mayores a cero.");
        }

        var items = request.Items
            .GroupBy(item => new { item.ProductoId, item.AlmacenId })
            .Select(group => new
            {
                group.Key.ProductoId,
                group.Key.AlmacenId,
                Cantidad = group.Sum(item => item.Cantidad)
            })
            .ToList();

        await using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            var inventarios = new List<Inventario>();

            foreach (var item in items)
            {
                var almacen = await _inventarioRepository.GetAlmacenAsync(item.AlmacenId);
                if (almacen == null)
                {
                    throw new ResourceNotFoundException($"Almacen con id {item.AlmacenId} no encontrado");
                }

                var inventario = await _inventarioRepository
                    .GetByProductoAndAlmacenAsync(item.ProductoId, item.AlmacenId);

                if (inventario == null)
                {
                    inventario = new Inventario
                    {
                        ProductoId = item.ProductoId,
                        AlmacenId = item.AlmacenId,
                        CantidadActual = item.Cantidad,
                        FechaActualizacion = DateTime.UtcNow
                    };
                    await _inventarioRepository.AddAsync(inventario);
                }
                else
                {
                    inventario.CantidadActual += item.Cantidad;
                    inventario.FechaActualizacion = DateTime.UtcNow;
                }

                inventarios.Add(inventario);
            }

            await _inventarioRepository.SaveChangesAsync();
            await transaction.CommitAsync();

            return inventarios.Select(ToResponse).ToList();
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    private static InventarioResponse ToResponse(Inventario inventario)
    {
        return new InventarioResponse
        {
            Id = inventario.Id,
            ProductoId = inventario.ProductoId,
            AlmacenId = inventario.AlmacenId,
            CantidadActual = inventario.CantidadActual,
            FechaActualizacion = inventario.FechaActualizacion
        };
    }
}
