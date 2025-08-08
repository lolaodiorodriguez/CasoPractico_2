using System.ComponentModel.DataAnnotations;

namespace Web_API.DTOs
{
    public class ProductoDto
    {
        public int Id { get; set; }

        [Required(AllowEmptyStrings = false)]
        [StringLength(120, ErrorMessage = "El nombre no puede superar 120 caracteres.")]
        public string Nombre { get; set; }

        
        [Range(typeof(decimal), "0.01", "79228162514264337593543950335",
            ErrorMessage = "El precio debe ser mayor a 0.")]
        public decimal Precio { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "El stock no puede ser negativo.")]
        public int Stock { get; set; }

        [StringLength(500, ErrorMessage = "La descripción no puede superar 500 caracteres.")]
        public string Descripcion { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = "La categoría es obligatoria.")]
        [RegularExpression("^(Fútbol|Básquetbol|Natación|Tenis)$",
            ErrorMessage = "Categoría no válida. Use: Fútbol, Básquetbol, Natación o Tenis.")]
        [StringLength(20)]
        public string Categoria { get; set; }
    }
}
