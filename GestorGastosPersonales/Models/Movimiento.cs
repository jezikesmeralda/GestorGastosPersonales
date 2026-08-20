using System.ComponentModel.DataAnnotations;

namespace GestorGastosPersonales.Models
{
    public class Movimiento
    {
        public int Id { get; set; }

        [Required]
        public TipoMovimiento Tipo { get; set; }

        [Required]
        [Range(0.01, 999999999)]
        public decimal Monto { get; set; }

        [Required]
        [MaxLength(200)]
        public string Descripcion { get; set; } = string.Empty;

        public DateTime Fecha { get; set; } = DateTime.Now;

        // Cuenta
        public int CuentaId { get; set; }

        public Cuenta? Cuenta { get; set; }

        // Categoria
        public int CategoriaId { get; set; }

        public Categoria? Categoria { get; set; }

        // Usuario
        public int UsuarioId { get; set; }

        public Usuario? Usuario { get; set; }
    }
}
