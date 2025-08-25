using System.ComponentModel.DataAnnotations;

namespace FoodSystem.Models
{
    public class Client
    {
        [Required]
        public int ClienteID_m { get; set; } = default!;

        [Required]
        public string Nombre_m { get; set; } = string.Empty;

        [Required]
        public string Apellido_m { get; set; } = string.Empty;

        [Required]
        public string Correo_m { get; set; }
        [Required]
        public string Contraseña_m { get; set; }
        public string Confirmar_Contraseña_m { get; set; }

    }
}
