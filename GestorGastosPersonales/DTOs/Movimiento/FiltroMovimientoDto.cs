using GestorGastosPersonales.Models;

namespace GestorGastosPersonales.DTOs.Movimiento
{
    public class FiltroMovimientoDto
    {
        public DateTime? FechaDesde { get; set; }
        public DateTime? FechaHasta { get; set; }
        public int? CategoriaId { get; set; }
        public int? CuentaId { get; set; }
        public TipoMovimiento? Tipo { get; set; }

        public int Pagina { get; set; } = 1;
        public int TamanioPagina { get; set; } = 20;
    }
}
