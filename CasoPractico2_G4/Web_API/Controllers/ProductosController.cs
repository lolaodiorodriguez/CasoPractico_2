using System.Linq;
using System.Net;
using System.Threading.Tasks;
using System.Web.Http;
using Modelos;                   
using Servicios;                 
using Servicios.Productos;       
using Web_API.DTOs;              

namespace Web_API.Controllers
{
    [Authorize] 
    [RoutePrefix("api/productos")]
    public class ProductosController : ApiController
    {
        private static readonly string[] CategoriasPermitidas =
            { "Fútbol", "Básquetbol", "Natación", "Tenis" };

        private readonly TiendaDBContext _ctx;
        private readonly ProductoServicio _servicio;

        public ProductosController()
        {
            _ctx = new TiendaDBContext();
            _servicio = new ProductoServicio(_ctx);
        }

        // GET api/productos
        [AllowAnonymous]
        [HttpGet, Route("")]
        public async Task<IHttpActionResult> GetAll()
        {
            var lista = await _servicio.ListarAsync();

            var dtos = lista.Select(p => new ProductoDto
            {
                Id = p.Id,
                Nombre = p.Nombre,
                Descripcion = p.Descripcion,
                Precio = p.Precio,
                Stock = p.Stock,
                Categoria = p.Categoria
            }).ToList();

            return Ok(dtos);
        }

        // GET api/productos/5
        [AllowAnonymous]
        [HttpGet, Route("{id:int}", Name = "GetProductoById")]
        public async Task<IHttpActionResult> GetById(int id)
        {
            var p = await _servicio.ObtenerPorIdAsync(id);
            if (p == null) return NotFound();

            var dto = new ProductoDto
            {
                Id = p.Id,
                Nombre = p.Nombre,
                Descripcion = p.Descripcion,
                Precio = p.Precio,
                Stock = p.Stock,
                Categoria = p.Categoria
            };

            return Ok(dto);
        }

        // POST api/productos
        [HttpPost, Route("")]
        public async Task<IHttpActionResult> Create([FromBody] ProductoDto dto)
        {
            if (dto == null) return BadRequest("Cuerpo vacío.");
            if (!ModelState.IsValid) return BadRequest(ModelState);
            if (!CategoriasPermitidas.Contains(dto.Categoria))
                return BadRequest("Categoría no válida.");

            var entity = new Producto
            {
                Nombre = dto.Nombre,
                Descripcion = dto.Descripcion,
                Precio = dto.Precio,
                Stock = dto.Stock,
                Categoria = dto.Categoria
            };

            await _servicio.CrearAsync(entity);
            await _ctx.SaveChangesAsync();

            dto.Id = entity.Id;
            return CreatedAtRoute("GetProductoById", new { id = dto.Id }, dto);
        }

        // PUT api/productos/5
        [HttpPut, Route("{id:int}")]
        public async Task<IHttpActionResult> Update(int id, [FromBody] ProductoDto dto)
        {
            if (dto == null) return BadRequest("Cuerpo vacío.");
            if (!ModelState.IsValid) return BadRequest(ModelState);
            if (!CategoriasPermitidas.Contains(dto.Categoria))
                return BadRequest("Categoría no válida.");

            var existente = await _servicio.ObtenerPorIdAsync(id);
            if (existente == null) return NotFound();

            existente.Nombre = dto.Nombre;
            existente.Descripcion = dto.Descripcion;
            existente.Precio = dto.Precio;
            existente.Stock = dto.Stock;
            existente.Categoria = dto.Categoria;

            await _servicio.ActualizarAsync(existente);
            await _ctx.SaveChangesAsync();

            return StatusCode(HttpStatusCode.NoContent);
        }

        // DELETE api/productos/5
        [HttpDelete, Route("{id:int}")]
        public async Task<IHttpActionResult> Delete(int id)
        {
            var existente = await _servicio.ObtenerPorIdAsync(id);
            if (existente == null) return NotFound();

            await _servicio.EliminarAsync(id);
            await _ctx.SaveChangesAsync();

            return StatusCode(HttpStatusCode.NoContent);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _ctx.Dispose();
            base.Dispose(disposing);
        }
    }
}
