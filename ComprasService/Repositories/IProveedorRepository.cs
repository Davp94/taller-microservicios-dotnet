using ComprasService.Models;

namespace ComprasService.Repositories;

public interface IProveedorRepository
{
    Task<Proveedor?> GetByIdAsync(int id);
}
