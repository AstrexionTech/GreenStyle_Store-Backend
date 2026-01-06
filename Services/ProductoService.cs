using GreenStyle_Store_Backend.DTOs.Producto;
using GreenStyle_Store_Backend.Models;
using Microsoft.EntityFrameworkCore;

namespace GreenStyle_Store_Backend.Services
{
    public class ProductoService : IProductoService
    {
        private readonly GreenStyleDbContext _context;

        public ProductoService(GreenStyleDbContext context)
        {
            _context = context;
        }

        // Listar Productos
        public async Task<IEnumerable<ProductoDto>> ListarProductos()
        {
            return await _context.Productos
                .Select(p => new ProductoDto
                {
                    Id = p.IdProducto,
                    Nombre = p.Nombre,
                    Descripcion = p.Descripcion,
                    Sku = p.Sku,
                    Precio = p.Precio,
                    Stock = p.Stock,
                    ImagenUrl = p.ImagenUrl,
                    CategoriaNombre = p.IdCategoriaNavigation.Nombre
                })
                .ToListAsync();
        }

        // Ver producto por ID
        public async Task<ProductoDto?> VerProducto(int id)
        {
            return await _context.Productos
                .Where(p => p.IdProducto == id)
                .Select(p => new ProductoDto
                {
                    Id = p.IdProducto,
                    Nombre = p.Nombre,
                    Descripcion = p.Descripcion,
                    Sku = p.Sku,
                    Precio = p.Precio,
                    Stock = p.Stock,
                    ImagenUrl = p.ImagenUrl,
                    CategoriaNombre = p.IdCategoriaNavigation.Nombre
                })
                .FirstOrDefaultAsync();
        }

        // Crear producto
        public async Task<ProductoDto> CrearProducto(CreateProductoDto dto)
        {
            // 1. Reglas de negocios
            if (dto.Stock < 0)
                throw new ArgumentException("El stock inicial no puede ser negativo");

            // 2. Convertir DTO a Entidad
            var nuevoProducto = new Producto
            {
                Nombre = dto.Nombre,
                Descripcion = dto.Descripcion,
                Sku = dto.Sku,
                Precio = (int)dto.Precio,
                Stock = dto.Stock,
                ImagenUrl = dto.ImagenUrl,
                IdCategoria = dto.CategoriaId,
                IdEstProducto = dto.EstadoProductoId
            };

            // 3. Guardar en la base de datos
            try
            {
                _context.Productos.Add(nuevoProducto);
                await _context.SaveChangesAsync();
            } 
            catch (DbUpdateException ex)
            {
                // Verificar si el SKU existe antes de cargarlos
                if (ex.InnerException != null && ex.InnerException.Message.Contains("UNIQUE"))
                    throw new ArgumentException("El SKU ingresado ya existe en el sistema");

                throw;
            }
            
            return new ProductoDto
            {
                Id = nuevoProducto.IdProducto,
                Nombre = nuevoProducto.Nombre,
                Descripcion = nuevoProducto.Descripcion,
                Precio = nuevoProducto.Precio,
                Stock = nuevoProducto.Stock,
                ImagenUrl = nuevoProducto.ImagenUrl,
                CategoriaNombre = "Se cargará en la próxima consulta"
            };
        }

        // Actualizar Producto por ID
        public async Task<ProductoDto?> ActualizarProducto(int id, UpdateProductoDto dto)
        {
            // 1. Buscamos el producto existente
            var productoExistente = await _context.Productos.FindAsync(id);

            if (productoExistente == null) 
                return null; // No encontrado

            // 2. Validación de SKU único al editar
            if (productoExistente.Sku != dto.Sku &&
                await _context.Productos.AnyAsync(p => p.Sku == dto.Sku))
            {
                throw new ArgumentException("El SKU ingresado ya pertenece a otro producto.");
            }

            // 3. Actualizar campos
            productoExistente.Nombre = dto.Nombre;
            productoExistente.Descripcion = dto.Descripcion;
            productoExistente.Precio = (int)dto.Precio;
            productoExistente.Stock = dto.Stock;
            productoExistente.ImagenUrl = dto.ImagenUrl;
            productoExistente.Sku = dto.Sku;
            productoExistente.IdCategoria = dto.CategoriaId;

            try
            {
                await _context.SaveChangesAsync();

                await _context.Entry(productoExistente).ReloadAsync();

                // Cargamos la relación de categoría para el DTO
                await _context.Entry(productoExistente).Reference(p => p.IdCategoriaNavigation).LoadAsync();
            }
            catch (DbUpdateException)
            {
                throw new Exception("Error al actualizar en la base de datos.");
            }

            // 4. Retornamos el DTO actualizado
            return new ProductoDto
            {
                Id = productoExistente.IdProducto,
                Nombre = productoExistente.Nombre,
                Descripcion = productoExistente.Descripcion,
                Sku = productoExistente.Sku,
                Precio = productoExistente.Precio,
                Stock = productoExistente.Stock,
                ImagenUrl = productoExistente.ImagenUrl,
                CategoriaNombre = productoExistente.IdCategoriaNavigation.Nombre
            };
        }

        // Eliminar producto por ID
        public async Task<bool> EliminarProducto(int id)
        {
            var producto = await _context.Productos.FindAsync(id);

            if (producto == null) 
                return false;

            _context.Productos.Remove(producto);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
