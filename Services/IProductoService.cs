using GreenStyle_Store_Backend.DTOs.Producto;

namespace GreenStyle_Store_Backend.Services
{
    public interface IProductoService
    {
        // Definición de métodos para el Servicio
        Task<IEnumerable<ProductoDto>> ListarProductos(); // Listar Productos
        Task<ProductoDto?> VerProducto(int id); // Ver producto por ID
        Task<ProductoDto> CrearProducto(CreateProductoDto dto); // Crear producto
        Task<ProductoDto?> ActualizarProducto(int id, UpdateProductoDto dto); // Actualizar producto
        Task<bool> EliminarProducto(int id); // Eliminar producto
    }
}
