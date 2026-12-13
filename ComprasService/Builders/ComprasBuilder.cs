using ComprasService.Dtos.Compras;
using ComprasService.Models;

namespace ComprasService.Builders;

public static class ComprasBuilder
{
    public static Compra ToEntity(CreateCompraRequest request, string codigo)
    {
        return new Compra
        {
            Codigo = codigo,
            Fecha = DateTime.UtcNow,
            ProveedorId = request.ProveedorId,
            UsuarioId = request.UsuarioId,
            DescuentoTotal = request.DescuentoTotal,
            Estado = "RECIBIDA",
            Detalle = request.Detalle,
            Observaciones = request.Observaciones,
            DetalleCompras = request.DetalleCompra.Select(detalle => new DetalleCompra
            {
                ProductoId = detalle.ProductoId,
                AlmacenId = detalle.AlmacenId,
                Cantidad = detalle.Cantidad,
                PrecioUnitarioCompra = detalle.PrecioUnitarioCompra,
                Observaciones = detalle.Observaciones
            }).ToList()
        };
    }

    public static CompraResponse ToResponseDto(Compra compra)
    {
        return new CompraResponse
        {
            Id = compra.Id,
            Codigo = compra.Codigo,
            Fecha = compra.Fecha,
            ProveedorId = compra.ProveedorId,
            ProveedorRazonSocial = compra.Proveedor.RazonSocial,
            ProveedorNroIdentificacion = compra.Proveedor.NroIdentificacion,
            UsuarioId = compra.UsuarioId,
            DescuentoTotal = compra.DescuentoTotal,
            Estado = compra.Estado,
            Detalle = compra.Detalle,
            Observaciones = compra.Observaciones
        };
    }
}
