using GestorGastosPersonales.DTOs.Categoria;
using GestorGastosPersonales.Repositories;

namespace GestorGastosPersonales.Services
{
    public class CategoriaService : ICategoriaService
    {
        private readonly IRepository<Models.Categoria> _repository;

        public CategoriaService(IRepository<Models.Categoria> repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<CategoriaDto>> GetAllAsync()
        {
            var categorias = await _repository.GetAllAsync();
            return categorias.Select(MapToDto);
        }

        public async Task<CategoriaDto?> GetByIdAsync(int id)
        {
            var categoria = await _repository.GetByIdAsync(id);
            return categoria is null ? null : MapToDto(categoria);
        }

        public async Task<CategoriaDto> CreateAsync(CrearCategoriaDto dto)
        {
            var categoria = new Models.Categoria
            {
                Nombre = dto.Nombre,
                Descripcion = dto.Descripcion,
                Activa = true,
                UsuarioId = 1
            };

            await _repository.AddAsync(categoria);
            await _repository.SaveChangesAsync();

            return MapToDto(categoria);
        }

        public async Task<bool> UpdateAsync(int id, ActualizarCategoriaDto dto)
        {
            var categoria = await _repository.GetByIdAsync(id);
            if (categoria is null) return false;

            categoria.Nombre = dto.Nombre;
            categoria.Descripcion = dto.Descripcion;
            categoria.Activa = dto.Activa;

            _repository.Update(categoria);
            return await _repository.SaveChangesAsync();
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var categoria = await _repository.GetByIdAsync(id);
            if (categoria is null) return false;

            _repository.Remove(categoria);
            return await _repository.SaveChangesAsync();
        }

        private static CategoriaDto MapToDto(Models.Categoria categoria)
        {
            return new CategoriaDto
            {
                Id = categoria.Id,
                Nombre = categoria.Nombre,
                Descripcion = categoria.Descripcion,
                Activa = categoria.Activa
            };
        }
    }
}