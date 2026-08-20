using System.ComponentModel.DataAnnotations;

namespace GestorGastosPersonales.Models
{
    public class Categoria
    {

        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [MaxLength(300)]
        public string? Descripcion { get; set; }

        public bool Activa { get; set; } = true;

        // Foreign Key
        public int UsuarioId { get; set; }

        // Navigation
        public Usuario? Usuario { get; set; }

        public ICollection<Movimiento> Movimientos { get; set; } = new List<Movimiento>();
    }
}
