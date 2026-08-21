using System.ComponentModel.DataAnnotations;

namespace GestorGastosPersonales.DTOs.Cuenta
{
    public class ActualizarCuentaDto
    {
        [Required]
        [MaxLength(100)]
        public string Nombre { get; set; } = string.Empty;

        public decimal SaldoInicial { get; set; }
        public bool Activa { get; set; }
    }
}
