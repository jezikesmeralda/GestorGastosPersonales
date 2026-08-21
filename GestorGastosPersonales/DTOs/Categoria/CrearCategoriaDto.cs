using System.ComponentModel.DataAnnotations;

namespace GestorGastosPersonales.DTOs.Categoria
{
    public class CrearCategoriaDto
    {
        [Required]
        [MaxLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [MaxLength(300)]
        public string? Descripcion { get; set; }
    }
}
