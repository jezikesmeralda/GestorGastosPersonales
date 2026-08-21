using GestorGastosPersonales.DTOs.Categoria;

namespace GestorGastosPersonales.Services
{
    public interface ICategoriaService
    {
        Task<IEnumerable<CategoriaDto>> GetAllAsync();
        Task<CategoriaDto?> GetByIdAsync(int id);
        Task<CategoriaDto> CreateAsync(CrearCategoriaDto dto);
        Task<bool> UpdateAsync(int id, ActualizarCategoriaDto dto);
        Task<bool> DeleteAsync(int id);
    }
}