using System.ComponentModel.DataAnnotations;

namespace GreenStyle_Store_Backend.DTOs.Direccion
{
    public class CreateDireccionDto
    {
        [Required(ErrorMessage = "El nombre de la dirección es obligatoria")]
        public required string Direccion { get; set; }

        [Required(ErrorMessage = "El código postal es obligatoria")]
        public int CodigoPostal { get; set; }

        [Required]
        public int IdUsuario { get; set; }

        [Required]
        public int IdComuna { get; set; }
    }
}
