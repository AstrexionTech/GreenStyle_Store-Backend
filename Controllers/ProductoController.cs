using GreenStyle_Store_Backend.DTOs.Producto;
using GreenStyle_Store_Backend.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GreenStyle_Store_Backend.Controllers
{
    [Route("api/productos")]
    [ApiController]
    public class ProductoController : ControllerBase
    {
        private readonly IProductoService _productoService;

        public ProductoController(IProductoService productoService)
        {
            _productoService = productoService;
        }

        // GET: api/productos
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProductoDto>>> GetProductos()
        {
            try
            {
                // Buscamos los productos en el servicio
                var productos = await _productoService.ListarProductos();

                // Retornar OK (200)
                return Ok(productos);
            }
            catch (Exception ex)
            {
                // Devuelve 401 y muestra mensaje de error
                return BadRequest(ex.Message);
            }
        }

        // GET: api/productos/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ProductoDto>> GetProducto(int id)
        {
            try
            {
                // Buscamos el producto por ID en el servicio
                var producto = await _productoService.VerProducto(id);

                // Si no existe, devuelve Not Found (404)
                if (producto == null) 
                    return NotFound();

                // Si existe, devuelve OK (200)
                return Ok(producto);
            }
            catch (Exception ex)
            {
                // Devuelve 401 y muestra mensaje de error
                return BadRequest(ex.Message);
            }
        }

        // POST: api/productos
        [HttpPost]
        public async Task<ActionResult<ProductoDto>> PostProducto(CreateProductoDto dto)
        {
            try
            {
                // Creamos el producto
                var productoCreado = await _productoService.CrearProducto(dto);

                // Devuelve 201 si el producto fue creado con éxito
                return Created();
            }
            catch (Exception ex)
            {
                // Devuelve 401 y muestra mensaje de error
                return BadRequest(ex.Message);
            }
        }

        // PUT: api/productos/{id}
        [HttpPut("{id}")]
        public async Task<ActionResult<ProductoDto>> PutProducto(int id, UpdateProductoDto dto)
        {
            try
            {
                // Variable para el producto actualizado en el servicio
                var productoActualizado = await _productoService.ActualizarProducto(id, dto);

                // Si no se encuentra el producto, devuelve 404
                if (productoActualizado == null)
                    return NotFound($"No se encontró el producto con ID {id}");

                // Si se encuentra, el producto se encuentra actualizado
                return Ok(productoActualizado);
            }
            catch (ArgumentException ex) // Captura el error sobre la duplicación del SKU
            {
                return BadRequest(ex.Message);
            }
        }

        // DELETE: api/productos/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProducto(int id)
        {
            try
            {
                // Variable del producto eliminado del servicio
                var eliminado = await _productoService.EliminarProducto(id);

                // Si no encuentra producto, devuelve 404
                if (!eliminado)
                    return NotFound();

                // Si encuentra, elimina el producto y devuelve 204
                return NoContent();
            }
            catch (Exception ex)
            {
                // Si existe error, devuelve 400
                return BadRequest(ex.Message);
            }
        }
    }
}
