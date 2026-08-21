using System.ComponentModel.DataAnnotations;

namespace GestorGastosPersonales.DTOs.Categoria
{
    public class ActualizarCategoriaDto
    {
        [Required]
        [MaxLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [MaxLength(300)]
        public string? Descripcion { get; set; }

        public bool Activa { get; set; }
    }
}
