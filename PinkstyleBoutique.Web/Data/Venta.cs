using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PinkstyleBoutique.Web.Data
{
    public class Venta
    {
        [Key]
        public int ID_Venta { get; set; }

        public DateTime Fecha_Hora { get; set; } = DateTime.Now;

        [Column(TypeName = "decimal(10,2)")]
        public decimal Total { get; set; }

        [Required(ErrorMessage = "Selecciona un método de pago")]
        public string Metodo_Pago { get; set; } = "Efectivo";

        // Llave foránea hacia Cliente
        public int ID_Cliente { get; set; }

        [ForeignKey("ID_Cliente")]
        public Cliente? Cliente { get; set; }

        // Relación M:N mediante Detalle_Venta
        public List<Detalle_Venta> DetallesVenta { get; set; } = new();
    }
}