using Modelos;
using System.Data.Entity;


namespace Servicios.Productos
{
    public class TiendaDBContext : DbContext
    {

        public TiendaDBContext() : base("TiendaDbConnection")
        {
        }

        public DbSet<Producto> Productos { get; set; }
    }
}

