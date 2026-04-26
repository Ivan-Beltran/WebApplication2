using Microsoft.Identity.Client;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication2.Models
{
    public class DetalleCompra
    {
        [Key]
        public int Id { get; set; }
        public int VideoJuegosId { get; set; }

        [ForeignKey("VideoJuegosId")]

        public VideoJuego VideoJuego { get; set; }
        public int Cantidad { get; set; }
        public decimal Total { get; set; }
        public string EstadoCompra { get; set; }
        public DateTime FechaHoraTransaccion { get; set; }
        public string CodigoTransaccion { get; set; }

        public int IdCompra { get; set; }

        [ForeignKey("IdCompra")]
        public Compra Compra { get; set; }

        

    }
}
