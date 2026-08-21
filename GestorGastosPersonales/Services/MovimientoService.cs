using GestorGastosPersonales.DTOs.Movimiento;
using GestorGastosPersonales.Repositories;

namespace GestorGastosPersonales.Services
{
    public class MovimientoService : IMovimientoService
    {
        private readonly IMovimientoRepository _repository;

        public MovimientoService(IMovimientoRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<MovimientoDto>> GetAllAsync()
        {
            var movimientos = await _repository.GetAllWithDetailsAsync();
            return movimientos.Select(MapToDto);
        }

        public async Task<MovimientoDto?> GetByIdAsync(int id)
        {
            var movimiento = await _repository.GetByIdWithDetailsAsync(id);
            return movimiento is null ? null : MapToDto(movimiento);
        }

        public async Task<MovimientoDto> CreateAsync(CrearMovimientoDto dto)
        {
            var movimiento = new Models.Movimiento
            {
                Tipo = dto.Tipo,
                Monto = dto.Monto,
                Descripcion = dto.Descripcion,
                Fecha = dto.Fecha ?? DateTime.UtcNow,
                CuentaId = dto.CuentaId,
                CategoriaId = dto.CategoriaId,
                UsuarioId = 1
            };

            await _repository.AddAsync(movimiento);
            await _repository.SaveChangesAsync();

            // volvemos a pedirlo con detalles para tener nombre de cuenta/categoria
            var creado = await _repository.GetByIdWithDetailsAsync(movimiento.Id);
            return MapToDto(creado!);
        }

        public async Task<bool> UpdateAsync(int id, ActualizarMovimientoDto dto)
        {
            var movimiento = await _repository.GetByIdAsync(id);
            if (movimiento is null) return false;

            movimiento.Tipo = dto.Tipo;
            movimiento.Monto = dto.Monto;
            movimiento.Descripcion = dto.Descripcion;
            movimiento.Fecha = dto.Fecha;
            movimiento.CuentaId = dto.CuentaId;
            movimiento.CategoriaId = dto.CategoriaId;

            _repository.Update(movimiento);
            return await _repository.SaveChangesAsync();
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var movimiento = await _repository.GetByIdAsync(id);
            if (movimiento is null) return false;

            _repository.Remove(movimiento);
            return await _repository.SaveChangesAsync();
        }

        private static MovimientoDto MapToDto(Models.Movimiento m)
        {
            return new MovimientoDto
            {
                Id = m.Id,
                Tipo = m.Tipo,
                Monto = m.Monto,
                Descripcion = m.Descripcion,
                Fecha = m.Fecha,
                CuentaId = m.CuentaId,
                CuentaNombre = m.Cuenta?.Nombre ?? string.Empty,
                CategoriaId = m.CategoriaId,
                CategoriaNombre = m.Categoria?.Nombre ?? string.Empty
            };
        }
    }
}