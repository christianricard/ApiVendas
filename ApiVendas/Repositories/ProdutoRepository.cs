using ApiVendas.Data;
using ApiVendas.Models;
using ApiVendas.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ApiVendas.Repositories
{
    public class ProdutoRepository : IProdutoRepository
    {
        private readonly AppDbContext _context;


        public ProdutoRepository(AppDbContext context)
        {
            _context = context;
        }


        public async Task<Produto> AdicionarAsync(Produto produto)
        {
            _context.Produtos.Add(produto);
            await _context.SaveChangesAsync();
            return produto;
        }

        public async Task<IEnumerable<Produto>> ListarAsync()
        {
            return await _context.Produtos.ToListAsync();
        }

        public async Task<Produto?> ObterPorIdAsync(int id)
        {
            return await _context.Produtos.FindAsync(id);
        }
    }
}
