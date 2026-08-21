using GestorGastosPersonales.Models;
using System.ComponentModel.DataAnnotations;

namespace GestorGastosPersonales.DTOs.Movimiento
{
    public class CrearMovimientoDto
    {
        [Required]
        public TipoMovimiento Tipo { get; set; }

        [Required]
        [Range(0.01, 999999999)]
        public decimal Monto { get; set; }

        [Required]
        [MaxLength(200)]
        public string Descripcion { get; set; } = string.Empty;

        public DateTime? Fecha { get; set; } // si no la mandan, usamos la actual

        [Required]
        public int CuentaId { get; set; }

        [Required]
        public int CategoriaId { get; set; }
    }
}
