using System.ComponentModel.DataAnnotations;

namespace Modelos
{
    public class Producto
    {
        [Required]
        [Key]
        public int Id { get; set; }

        [Required]
        public string Nombre { get; set; }

        [Range(0.01, double.MaxValue, ErrorMessage = "El precio debe ser mayor q    ue 0")]
        public decimal Precio { get; set; }

        public string Descripcion { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "El stock no puede ser negativo")]
        public int Stock { get; set; }

        [Required]
        public string Categoria { get; set; }


    }
}
