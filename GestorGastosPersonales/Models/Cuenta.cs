using System.ComponentModel.DataAnnotations;

namespace GestorGastosPersonales.Models
{
    public class Cuenta
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Nombre { get; set; } = string.Empty;

        public decimal SaldoInicial { get; set; }

        public bool Activa { get; set; } = true;

        // Foreign Key
        public int UsuarioId { get; set; }

        // Navigation Property
        public Usuario? Usuario { get; set; }

        public ICollection<Movimiento> Movimientos { get; set; } = new List<Movimiento>();
    }
}
