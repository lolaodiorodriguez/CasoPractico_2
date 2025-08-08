using Modelos;
using Productos;
using Servicios.Productos;
using System.Collections.Generic;
using System.Data.Entity;
using System.Threading.Tasks;

namespace Servicios
{
    public class ProductoServicio : IProductoServicio
    {
        private readonly TiendaDBContext _ctx;

       
        public ProductoServicio(TiendaDBContext ctx)
        {
            _ctx = ctx;
        }

  

        public Task<List<Producto>> ListarAsync()
        {
            return _ctx.Productos.ToListAsync();
        }

        public Task<Producto> ObtenerPorIdAsync(int id)
        {
            return _ctx.Productos.FirstOrDefaultAsync(p => p.Id == id);
        }

        public Task CrearAsync(Producto producto)
        {
            _ctx.Productos.Add(producto);
       
            return Task.CompletedTask;
        }

        public Task ActualizarAsync(Producto producto)
        {
            
            _ctx.Entry(producto).State = EntityState.Modified;
            return Task.CompletedTask;
        }

        public async Task EliminarAsync(int id)
        {
            var existente = await ObtenerPorIdAsync(id);
            if (existente != null)
            {
                _ctx.Productos.Remove(existente);
            }
        }
    }
}
