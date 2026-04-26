using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication2.Models
{
    public class Compra
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public DateTime FechaCompra { get; set; } = DateTime.Now;
        [Required]
        public int UsuarioId { get; set; }
        [ForeignKey("UsuarioId")]
        public Usuario Usuario { get; set; }

       


    }
}
