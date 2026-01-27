using GreenStyle_Store_Backend.DTOs.Direccion;
using GreenStyle_Store_Backend.Models;
using Microsoft.EntityFrameworkCore;

namespace GreenStyle_Store_Backend.Services
{
    public class DireccionService : IDireccionService
    {
        private readonly GreenStyleDbContext _context;

        public DireccionService(GreenStyleDbContext context)
        {
            _context = context;
        }

        // Listar Direcciones por Cliente
        public async Task<IEnumerable<DireccionDto>> ListarDirecciones(int id_usuario)
        {
            return await _context.Direcciones
                .Where(d => d.IdUsuario == id_usuario)
                .Select(d => new DireccionDto
                {
                    Id = d.IdDireccion,
                    Direccion = d.Direccion1,
                    CodigoPostal = d.CodigoPostal,
                    ComunaNombre = d.IdComunaNavigation.Descripcion
                })
                .ToListAsync();
        }

        // Ver dirección por ID
        public async Task<DireccionDto?> VerDireccion(int id)
        {
            return await _context.Direcciones
                .Where(d => d.IdDireccion == id)
                .Select(d => new DireccionDto
                {
                    Id = d.IdDireccion,
                    Direccion = d.Direccion1,
                    CodigoPostal = d.CodigoPostal,
                    ComunaNombre = d.IdComunaNavigation.Descripcion
                })
                .FirstOrDefaultAsync();
        }

        // Crear dirección
        public async Task<DireccionDto> CrearDireccion(CreateDireccionDto dto)
        {
            // 1. Reglas de negocio
            if (dto.Direccion.Length < 3)
                throw new ArgumentException("La dirección debe tener a lo menos 3 caracteres");

            // 2. Convertir DTO a entidad
            var nuevaDireccion = new Direccion
            {
                Direccion1 = dto.Direccion,
                CodigoPostal = dto.CodigoPostal,
                IdUsuario = dto.IdUsuario,
                IdComuna = dto.IdComuna
            };

            // 3. Guardar en la base de datos
            _context.Direcciones.Add(nuevaDireccion);
            await _context.SaveChangesAsync();

            return new DireccionDto
            {
                Direccion = nuevaDireccion.Direccion1,
                CodigoPostal = nuevaDireccion.CodigoPostal,
                UsuarioNombre = "Se cargará en la próxima consulta",
                ComunaNombre = "Se cargará en la próxima consulta"
            };
        }

        // Actualizar Dirección por ID
        public async Task<DireccionDto?> ActualizarDireccion(int id, UpdateDireccionDto dto)
        {
            // 1. Buscamos la dirección existente
            var direccionExistente = await _context.Direcciones.FindAsync(id);

            if (direccionExistente is null)
                return null; // No encontrado

            // 2. Actualizar campos
            direccionExistente.Direccion1 = dto.Direccion;
            direccionExistente.CodigoPostal = dto.CodigoPostal;
            direccionExistente.IdComuna = dto.IdComuna;

            try
            {
                await _context.SaveChangesAsync();
                await _context.Entry(direccionExistente).ReloadAsync();

                // Cargamos la relación de categoría para el DTO
                await _context.Entry(direccionExistente).Reference(d => d.IdComunaNavigation).LoadAsync();
            }
            catch (DbUpdateException)
            {
                throw new Exception("Error al actualizar en la base de datos");
            }

            return new DireccionDto
            {
                Direccion = direccionExistente.Direccion1,
                CodigoPostal = direccionExistente.CodigoPostal,
                ComunaNombre = direccionExistente.IdComunaNavigation.Descripcion
            };
        }

        // Eliminar dirección por ID
        public async Task<bool> EliminarDireccion(int id)
        {
            var direccion = await _context.Direcciones.FindAsync(id);

            if (direccion is null)
                return false;

            _context.Direcciones.Remove(direccion);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
