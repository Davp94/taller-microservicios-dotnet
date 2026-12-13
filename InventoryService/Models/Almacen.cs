namespace InventoryService.Models;

public class Almacen
{
    public int Id { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public int SucursalId { get; set; }
    public Sucursal? Sucursal { get; set; }
    public ICollection<Inventario> Inventarios { get; set; } = [];
}
