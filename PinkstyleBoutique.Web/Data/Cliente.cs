using System.ComponentModel.DataAnnotations;

namespace PinkstyleBoutique.Web.Data
{
    public class Cliente
    {
        [Key]
        public int ID_Cliente { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio")]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "El correo es obligatorio")]
        [EmailAddress(ErrorMessage = "Correo no válido")]
        public string Correo { get; set; } = string.Empty;

        [Required(ErrorMessage = "La contraseña es obligatoria")]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "La dirección de envío es obligatoria")]
        public string Direccion_Envio { get; set; } = string.Empty;

        // Relación 1:N con Venta
        public List<Venta> Ventas { get; set; } = new();
    }
}