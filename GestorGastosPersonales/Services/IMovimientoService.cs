using GestorGastosPersonales.DTOs.Movimiento;

namespace GestorGastosPersonales.Services
{
    public interface IMovimientoService
    {
        Task<IEnumerable<MovimientoDto>> GetAllAsync();
        Task<MovimientoDto?> GetByIdAsync(int id);
        Task<MovimientoDto> CreateAsync(CrearMovimientoDto dto);
        Task<bool> UpdateAsync(int id, ActualizarMovimientoDto dto);
        Task<bool> DeleteAsync(int id);
    }
}