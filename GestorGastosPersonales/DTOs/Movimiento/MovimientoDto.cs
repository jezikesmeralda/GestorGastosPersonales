using GestorGastosPersonales.Models;

namespace GestorGastosPersonales.DTOs.Movimiento
{
    public class MovimientoDto
    {
        public int Id { get; set; }
        public TipoMovimiento Tipo { get; set; }
        public decimal Monto { get; set; }
        public string Descripcion { get; set; } = string.Empty;
        public DateTime Fecha { get; set; }

        public int CuentaId { get; set; }
        public string CuentaNombre { get; set; } = string.Empty;

        public int CategoriaId { get; set; }
        public string CategoriaNombre { get; set; } = string.Empty;
    }
}
