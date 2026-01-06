using System.ComponentModel.DataAnnotations;

namespace GreenStyle_Store_Backend.DTOs.Producto
{
    public class UpdateProductoDto
    {
        [Required]
        public required string Nombre { get; set; }
        public required string Descripcion { get; set; }

        [Required]
        public required string Sku { get; set; }

        [Range(1, int.MaxValue)]
        public decimal Precio { get; set; }

        [Range(0, int.MaxValue)]
        public int Stock { get; set; }

        public string? ImagenUrl { get; set; }

        [Required]
        public int CategoriaId { get; set; }
    }
}
