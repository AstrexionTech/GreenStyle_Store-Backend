using GreenStyle_Store_Backend.DTOs.Direccion;

namespace GreenStyle_Store_Backend.Services
{
    public interface IDireccionService
    {
        // Definición de métodos para el Servicio
        Task<IEnumerable<DireccionDto>> ListarDirecciones(int id_usuario); // Listar direcciones por Cliente
        Task<DireccionDto?> VerDireccion(int id); // Ver dirección por ID
        Task<DireccionDto> CrearDireccion(CreateDireccionDto dto); // Crear dirección
        Task<DireccionDto?> ActualizarDireccion(int id, UpdateDireccionDto dto); // Actualizar dirección por ID
        Task<bool> EliminarDireccion(int id); // Eliminar dirección por ID
    }
}
