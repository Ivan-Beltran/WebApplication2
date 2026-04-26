using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication2.Models
{
    public class VideoJuego
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Titulo { get; set; }
        [Required]
        public decimal Precio { get; set; }
        [Required]

        public int CategoriaId { get; set; }

        [ForeignKey("CategoriaId")]
        public Categoria? Categoria { get; set; }
        [Required]
        public string Descripcion {  get; set; }

        public string? Imagen { get; set; }


        public DateTime FechaAgregado { get; set; } = DateTime.Now;

        public bool Oferta { get; set; }    

        public int EdadMinima { get; set; }

        //public ICollection<Compra> Compras { get; set; }


    }
}
