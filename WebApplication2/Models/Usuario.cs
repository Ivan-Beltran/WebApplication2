using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication2.Models
{
    public class Usuario
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Nombre { get; set; }
        [Required]
        [StringLength(200)]
        public string Correo { get; set; }
        [Required]
        public byte[] Password { get; set; }
        [Required ]

        public string Salt { get; set; }
        public DateTime FechaRegistro { get; set; } = DateTime.Now;

        public int IdRol { get; set; }

        [ForeignKey("IdRol")]
        public Rol Rol { get; set; }

        public ICollection<Compra> Compra {  get; set; }

    }
}
