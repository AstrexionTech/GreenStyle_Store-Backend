using System.ComponentModel.DataAnnotations;

namespace GreenStyle_Store_Backend.DTOs.Producto
{
    public class CreateProductoDto
    {
        [Required(ErrorMessage = "El nombre es obligatorio")]
        public required string Nombre { get; set; }

        [Required(ErrorMessage = "La descripción es obligatoria")]
        public required string Descripcion { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "El precio debe ser mayor a 0")]
        public decimal Precio { get; set; }

        [Required]
        public required string Sku { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "El stock no puede ser negativo")]
        public int Stock { get; set; }

        public required string ImagenUrl { get; set; }

        [Required]
        public int CategoriaId { get; set; }

        [Required]
        public int EstadoProductoId { get; set; }
    }
}
