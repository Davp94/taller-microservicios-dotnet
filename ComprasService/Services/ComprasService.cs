using ComprasService.Builders;
using ComprasService.Clients;
using ComprasService.Data;
using ComprasService.Dtos.Compras;
using ComprasService.Exceptions;
using ComprasService.Repositories;

namespace ComprasService.Services;

public class ComprasService(
    ICompraRepository compraRepository,
    IProveedorRepository proveedorRepository,
    IInventoryClient inventoryClient,
    ComprasDbContext context) : IComprasService
{
    private readonly ICompraRepository _compraRepository = compraRepository;
    private readonly IProveedorRepository _proveedorRepository = proveedorRepository;
    private readonly IInventoryClient _inventoryClient = inventoryClient;
    private readonly ComprasDbContext _context = context;

    public async Task<CompraResponse> CreateCompraAsync(CreateCompraRequest request)
    {
        if (request.DetalleCompra == null || request.DetalleCompra.Count == 0)
        {
            throw new BusinessRuleException("La compra debe incluir al menos un producto.");
        }

        if (request.DetalleCompra.Any(detalle =>
                detalle.Cantidad <= 0 || detalle.PrecioUnitarioCompra < 0))
        {
            throw new BusinessRuleException(
                "Las cantidades deben ser mayores a cero y los precios no pueden ser negativos.");
        }

        var proveedor = await _proveedorRepository.GetByIdAsync(request.ProveedorId);
        if (proveedor == null)
        {
            throw new ResourceNotFoundException($"Proveedor con id {request.ProveedorId} no encontrado");
        }

        var codigo = $"BLUMC-{await _compraRepository.GetNextCodigoSeqAsync():D5}";
        var compra = ComprasBuilder.ToEntity(request, codigo);

        await using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            var created = await _compraRepository.CreateCompraAsync(compra);
            await _inventoryClient.IncrementarStockAsync(request.DetalleCompra);
            await transaction.CommitAsync();
            return ComprasBuilder.ToResponseDto(created);
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }
}
