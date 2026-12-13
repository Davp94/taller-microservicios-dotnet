namespace InventoryService.Dtos.Inventario;

public class InventarioResponse
{
    public int Id { get; set; }
    public int ProductoId { get; set; }
    public int AlmacenId { get; set; }
    public int CantidadActual { get; set; }
    public DateTime FechaActualizacion { get; set; }
}
