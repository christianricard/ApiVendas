using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ApiVendas.Data;
using ApiVendas.Models;

namespace ApiVendas.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PedidoController : ControllerBase
    {
        private readonly AppDbContext _context;
        public PedidoController(AppDbContext context) { _context = context; }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Pedido>>> GetAll()
        {
            return await _context.Pedidos
                .Include(p => p.Cliente)
                .Include(p => p.Itens)
                    .ThenInclude(i => i.Produto)
                .AsNoTracking()
                .ToListAsync();
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<Pedido>> Get(int id)
        {
            var pedido = await _context.Pedidos
                .Include(p => p.Cliente)
                .Include(p => p.Itens)
                    .ThenInclude(i => i.Produto)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (pedido == null) return NotFound();
            return pedido;
        }

        public class ItemPedidoDto { public int ProdutoId { get; set; } public int Quantidade { get; set; } }
        public class PedidoCreateDto { public int ClienteId { get; set; } public List<ItemPedidoDto> Itens { get; set; } = new(); }

        [HttpPost]
        public async Task<ActionResult<Pedido>> Create([FromBody] PedidoCreateDto dto)
        {
            if (dto == null) return BadRequest();
            if (dto.ClienteId <= 0) return BadRequest("ClienteId inválido.");
            if (dto.Itens == null || !dto.Itens.Any()) return BadRequest("Pedido deve possuir pelo menos 1 item.");

            var cliente = await _context.Clientes.FindAsync(dto.ClienteId);
            if (cliente == null) return BadRequest("Cliente não encontrado.");

            var produtoIds = dto.Itens.Select(i => i.ProdutoId).Distinct().ToList();
            var produtos = await _context.Produtos.Where(p => produtoIds.Contains(p.Id)).ToListAsync();

            var faltantes = produtoIds.Except(produtos.Select(p => p.Id)).ToList();
            if (faltantes.Any()) return BadRequest($"Produtos não encontrados: {string.Join(',', faltantes)}");

            var pedido = new Pedido { ClienteId = dto.ClienteId, Data = DateTime.UtcNow, Itens = new List<ItemPedido>() };

            foreach (var it in dto.Itens)
            {
                if (it.Quantidade <= 0) return BadRequest("Quantidade deve ser maior que zero.");
                var prod = produtos.First(p => p.Id == it.ProdutoId);
                pedido.Itens.Add(new ItemPedido { ProdutoId = prod.Id, Quantidade = it.Quantidade });
            }

            _context.Pedidos.Add(pedido);
            await _context.SaveChangesAsync();

            var pedidoComItens = await _context.Pedidos
                .Include(p => p.Itens)
                    .ThenInclude(i => i.Produto)
                .FirstOrDefaultAsync(p => p.Id == pedido.Id);

            pedidoComItens.Total = pedidoComItens.Itens.Sum(i => i.Quantidade * i.Produto.Preco);
            _context.Pedidos.Update(pedidoComItens);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(Get), new { id = pedidoComItens.Id }, pedidoComItens);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] PedidoCreateDto dto)
        {
            var pedido = await _context.Pedidos
                .Include(p => p.Itens)
                .ThenInclude(i => i.Produto)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (pedido == null) return NotFound();
            if (dto.Itens == null || !dto.Itens.Any()) return BadRequest("Pedido deve possuir pelo menos 1 item.");

            var produtoIds = dto.Itens.Select(i => i.ProdutoId).Distinct().ToList();
            var produtos = await _context.Produtos.Where(p => produtoIds.Contains(p.Id)).ToListAsync();

            var faltantes = produtoIds.Except(produtos.Select(p => p.Id)).ToList();
            if (faltantes.Any()) return BadRequest($"Produtos não encontrados: {string.Join(',', faltantes)}");

            _context.ItensPedido.RemoveRange(pedido.Itens);
            await _context.SaveChangesAsync();

            pedido.Itens = new List<ItemPedido>();
            foreach (var it in dto.Itens)
            {
                if (it.Quantidade <= 0) return BadRequest("Quantidade deve ser maior que zero.");
                var prod = produtos.First(p => p.Id == it.ProdutoId);
                pedido.Itens.Add(new ItemPedido { ProdutoId = prod.Id, Quantidade = it.Quantidade });
            }

            await _context.SaveChangesAsync();

            var pedidoAtualizado = await _context.Pedidos
                .Include(p => p.Itens)
                    .ThenInclude(i => i.Produto)
                .FirstOrDefaultAsync(p => p.Id == id);

            pedidoAtualizado.Total = pedidoAtualizado.Itens.Sum(i => i.Quantidade * i.Produto.Preco);
            _context.Pedidos.Update(pedidoAtualizado);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var pedido = await _context.Pedidos
                .Include(p => p.Itens)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (pedido == null) return NotFound();

            _context.ItensPedido.RemoveRange(pedido.Itens);
            _context.Pedidos.Remove(pedido);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
