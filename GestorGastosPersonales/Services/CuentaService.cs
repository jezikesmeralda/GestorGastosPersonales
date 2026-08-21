using GestorGastosPersonales.DTOs.Cuenta;
using GestorGastosPersonales.Repositories;

namespace GestorGastosPersonales.Services
{
    public class CuentaService : ICuentaService
    {
        private readonly IRepository<Models.Cuenta> _repository;

        public CuentaService(IRepository<Models.Cuenta> repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<CuentaDto>> GetAllAsync()
        {
            var cuentas = await _repository.GetAllAsync();
            return cuentas.Select(MapToDto);
        }

        public async Task<CuentaDto?> GetByIdAsync(int id)
        {
            var cuenta = await _repository.GetByIdAsync(id);
            return cuenta is null ? null : MapToDto(cuenta);
        }

        public async Task<CuentaDto> CreateAsync(CrearCuentaDto dto)
        {
            var cuenta = new Models.Cuenta
            {
                Nombre = dto.Nombre,
                SaldoInicial = dto.SaldoInicial,
                Activa = true,
                UsuarioId = 1 // por ahora fijo, hasta que agreguemos autenticación
            };

            await _repository.AddAsync(cuenta);
            await _repository.SaveChangesAsync();

            return MapToDto(cuenta);
        }

        public async Task<bool> UpdateAsync(int id, ActualizarCuentaDto dto)
        {
            var cuenta = await _repository.GetByIdAsync(id);
            if (cuenta is null) return false;

            cuenta.Nombre = dto.Nombre;
            cuenta.SaldoInicial = dto.SaldoInicial;
            cuenta.Activa = dto.Activa;

            _repository.Update(cuenta);
            return await _repository.SaveChangesAsync();
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var cuenta = await _repository.GetByIdAsync(id);
            if (cuenta is null) return false;

            _repository.Remove(cuenta);
            return await _repository.SaveChangesAsync();
        }

        private static CuentaDto MapToDto(Models.Cuenta cuenta)
        {
            return new CuentaDto
            {
                Id = cuenta.Id,
                Nombre = cuenta.Nombre,
                SaldoInicial = cuenta.SaldoInicial,
                Activa = cuenta.Activa
            };
        }
    }
}