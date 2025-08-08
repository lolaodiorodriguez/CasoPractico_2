
using Modelos;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Productos
{
    public interface IProductoServicio
    {
        Task<List<Producto>> ListarAsync();
        Task<Producto> ObtenerPorIdAsync(int id);
        Task CrearAsync(Producto producto);
        Task ActualizarAsync(Producto producto);
        Task EliminarAsync(int id);
    }
}

