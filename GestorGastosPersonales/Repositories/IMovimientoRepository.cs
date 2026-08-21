using GestorGastosPersonales.Models;

namespace GestorGastosPersonales.Repositories
{
    public interface IMovimientoRepository : IRepository<Movimiento>
    {
       
        Task<Movimiento?> GetByIdWithDetailsAsync(int id);
        Task<IEnumerable<Movimiento>> GetAllWithDetailsAsync();
    }
}