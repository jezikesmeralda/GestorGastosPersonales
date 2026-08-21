using GestorGastosPersonales.Models;
using System.ComponentModel.DataAnnotations;

namespace GestorGastosPersonales.DTOs.Movimiento
{
    public class ActualizarMovimientoDto
    {
        [Required]
        public TipoMovimiento Tipo { get; set; }

        [Required]
        [Range(0.01, 999999999)]
        public decimal Monto { get; set; }

        [Required]
        [MaxLength(200)]
        public string Descripcion { get; set; } = string.Empty;

        [Required]
        public DateTime Fecha { get; set; }

        [Required]
        public int CuentaId { get; set; }

        [Required]
        public int CategoriaId { get; set; }
    }
}
