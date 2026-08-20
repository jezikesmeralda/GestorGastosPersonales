using System.ComponentModel.DataAnnotations;

namespace GestorGastosPersonales.Models
{
    public class Usuario
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [MaxLength(150)]
        public string Email { get; set; } = string.Empty;

        public DateTime FechaRegistro { get; set; } = DateTime.Now;

        // Relaciones
        public ICollection<Cuenta> Cuentas { get; set; } = new List<Cuenta>();

        public ICollection<Categoria> Categorias { get; set; } = new List<Categoria>();

        public ICollection<Movimiento> Movimientos { get; set; } = new List<Movimiento>();
    }
}
    