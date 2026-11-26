using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PinkstyleBoutique.Web.Data
{
    public class Detalle_Venta
    {
        [Key]
        public int ID_Detalle { get; set; }

        public int ID_Venta { get; set; }
        [ForeignKey("ID_Venta")]
        public Venta? Venta { get; set; }

        public int ID_Producto { get; set; }
        [ForeignKey("ID_Producto")]
        public Producto? Producto { get; set; }

        [Required]
        public int Cantidad { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal Subtotal { get; set; }
    }
}