using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ApiVendas.Data;
using ApiVendas.Models;

namespace ApiVendas.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ClienteController : ControllerBase
    {
        private readonly AppDbContext _context;
        public ClienteController(AppDbContext context) { _context = context; }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Cliente>>> GetAll() =>
            await _context.Clientes.AsNoTracking().ToListAsync();

        [HttpGet("{id:int}")]
        public async Task<ActionResult<Cliente>> Get(int id)
        {
            var cliente = await _context.Clientes.FindAsync(id);
            if (cliente == null) return NotFound();
            return cliente;
        }

        [HttpPost]
        public async Task<ActionResult<Cliente>> Create([FromBody] Cliente cliente)
        {
            if (cliente == null) return BadRequest();
            if (string.IsNullOrWhiteSpace(cliente.Nome)) return BadRequest("Nome é obrigatório.");
            if (string.IsNullOrWhiteSpace(cliente.Email)) return BadRequest("Email é obrigatório.");

            _context.Clientes.Add(cliente);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(Get), new { id = cliente.Id }, cliente);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] Cliente cliente)
        {
            if (id != cliente.Id) return BadRequest("Id incompatível.");
            var exists = await _context.Clientes.AnyAsync(c => c.Id == id);
            if (!exists) return NotFound();

            if (string.IsNullOrWhiteSpace(cliente.Nome)) return BadRequest("Nome é obrigatório.");
            if (string.IsNullOrWhiteSpace(cliente.Email)) return BadRequest("Email é obrigatório.");

            _context.Entry(cliente).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var cliente = await _context.Clientes.FindAsync(id);
            if (cliente == null) return NotFound();

            var temPedido = await _context.Pedidos.AnyAsync(p => p.ClienteId == id);
            if (temPedido) return BadRequest("Cliente possui pedidos e não pode ser excluído.");

            _context.Clientes.Remove(cliente);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
