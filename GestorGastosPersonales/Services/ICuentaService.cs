using GestorGastosPersonales.DTOs.Cuenta;

namespace GestorGastosPersonales.Services
{
    public interface ICuentaService
    {
        Task<IEnumerable<CuentaDto>> GetAllAsync();
        Task<CuentaDto?> GetByIdAsync(int id);
        Task<CuentaDto> CreateAsync(CrearCuentaDto dto);
        Task<bool> UpdateAsync(int id, ActualizarCuentaDto dto);
        Task<bool> DeleteAsync(int id);
    }
}