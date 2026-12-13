using ComprasService.Models;

namespace ComprasService.Repositories;

public interface ICompraRepository
{
    Task<Compra> CreateCompraAsync(Compra compra);
    Task<int> GetNextCodigoSeqAsync();
}
