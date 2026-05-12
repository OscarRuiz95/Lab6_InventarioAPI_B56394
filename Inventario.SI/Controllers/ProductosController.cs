using Microsoft.AspNetCore.Mvc;
using Inventario.DA;
using Inventario.MODEL;

namespace Inventario.SI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductosController : ControllerBase
    {
        private readonly IProductoRepository _repo;

        public ProductosController(IProductoRepository repo)
        {
            _repo = repo;
        }

        // GET: api/Productos
        [HttpGet]
        public ActionResult<IEnumerable<Producto>> Get()
        {
            var productos = _repo.ObtenerTodos();
            return Ok(productos);
        }

        // GET: api/Productos/5
        [HttpGet("{id}")]
        public ActionResult<Producto> GetById(int id)
        {
            var producto = _repo.ObtenerPorId(id);
            if (producto == null) return NotFound();
            return Ok(producto);
        }

        // POST: api/Productos
        [HttpPost]
        public ActionResult<Producto> Create([FromBody] Producto producto)
        {
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            _repo.Agregar(producto);

            return CreatedAtAction(nameof(GetById), new { id = producto.Id }, producto);
        }

        // PUT: api/Productos/5
        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] Producto producto)
        {
            if (id != producto.Id)
            {
                return BadRequest("El id del recurso no coincide con el id de la ruta.");
            }

            var exist = _repo.ObtenerPorId(id);
            if (exist == null) return NotFound();

            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            // Copy updatable fields (to be safe)
            exist.Nombre = producto.Nombre;
            exist.Precio = producto.Precio;
            exist.Categoria = producto.Categoria;
            exist.Activo = producto.Activo;

            _repo.Actualizar(exist);

            return NoContent();
        }

        // DELETE: api/Productos/5
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var exist = _repo.ObtenerPorId(id);
            if (exist == null) return NotFound();

            _repo.Eliminar(id);
            return NoContent();
        }
    }
}
