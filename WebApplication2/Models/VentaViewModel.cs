namespace WebApplication2.Models
{
    public class VentaViewModel
    {
        public int Id { get; set; }
        public DateTime FechaCompra { get; set; }
        public string Videojuegos { get; set; }
        public int Cantidad { get; set; }
        public decimal Total { get; set; }
        public string EstadoCompra { get; set; }
        public DateTime FechaHoraTransaccion { get; set; }
        public string CodigoTransaccion { get; set; }
    }
}
