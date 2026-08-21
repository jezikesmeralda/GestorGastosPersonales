namespace GestorGastosPersonales.DTOs.Cuenta
{
    public class CuentaDto
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public decimal SaldoInicial { get; set; }
        public bool Activa { get; set; }
    }
}
