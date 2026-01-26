using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ApiVendas.Data;
using ApiVendas.Models;

namespace ApiVendas.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ItemPedidoController : ControllerBase
    {
        private readonly AppDbContext _context;
        public ItemPedidoController(AppDbContext context) { _context = context; }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ItemPedido>>> GetAll()
        {
            return await _context.ItensPedido
                .Include(i => i.Produto)
                .Include(i => i.Pedido)
                .AsNoTracking()
                .ToListAsync();
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<ItemPedido>> Get(int id)
        {
            var item = await _context.ItensPedido
                .Include(i => i.Produto)
                .Include(i => i.Pedido)
                .FirstOrDefaultAsync(i => i.Id == id);

            if (item == null) return NotFound();
            return item;
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _context.ItensPedido.FindAsync(id);
            if (item == null) return NotFound();

            var pedido = await _context.Pedidos
                .Include(p => p.Itens)
                .ThenInclude(i => i.Produto)
                .FirstOrDefaultAsync(p => p.Id == item.PedidoId);

            _context.ItensPedido.Remove(item);
            await _context.SaveChangesAsync();

            if (pedido != null)
            {
                pedido.Total = pedido.Itens.Sum(i => i.Quantidade * i.Produto.Preco);
                _context.Pedidos.Update(pedido);
                await _context.SaveChangesAsync();
            }

            return NoContent();
        }
    }
}
