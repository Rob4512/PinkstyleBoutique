using Microsoft.EntityFrameworkCore;

namespace PinkstyleBoutique.Web.Data
{
    public class AppBdContext : DbContext
    {
        public AppBdContext(DbContextOptions<AppBdContext> options) : base(options)
        {
        }

        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<Producto> Productos { get; set; }
        public DbSet<Venta> Ventas { get; set; }
        public DbSet<Detalle_Venta> Detalles_Venta { get; set; }
    }
}