using GestorGastosPersonales.Data;
using GestorGastosPersonales.Models;
using Microsoft.EntityFrameworkCore;

namespace GestorGastosPersonales.Repositories
{
    public class MovimientoRepository : Repository<Movimiento>, IMovimientoRepository
    {
        public MovimientoRepository(GestorGastosDbContext context) : base(context)
        {
        }

        public async Task<Movimiento?> GetByIdWithDetailsAsync(int id)
        {
            return await _dbSet
                .Include(m => m.Cuenta)
                .Include(m => m.Categoria)
                .FirstOrDefaultAsync(m => m.Id == id);
        }

        public async Task<IEnumerable<Movimiento>> GetAllWithDetailsAsync()
        {
            return await _dbSet
                .Include(m => m.Cuenta)
                .Include(m => m.Categoria)
                .OrderByDescending(m => m.Fecha)
                .ToListAsync();
        }
    }
}