namespace GreenStyle_Store_Backend.DTOs.Producto
{
    public class ProductoDto
    {
        public int Id { get; set; }
        public string? Nombre { get; set; }
        public string? Descripcion { get; set; }
        public string? Sku { get; set; }
        public decimal Precio { get; set; }
        public int Stock { get; set; }
        public string? ImagenUrl { get; set; }
        public string? CategoriaNombre { get; set; }
    }
}
