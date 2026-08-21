using System.ComponentModel.DataAnnotations;

namespace GestorGastosPersonales.DTOs.Cuenta
{
    public class CrearCuentaDto
    {
        [Required]
        [MaxLength(100)]
        public string Nombre { get; set; } = string.Empty;

        public decimal SaldoInicial { get; set; }
    }
}
