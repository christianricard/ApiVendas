using ApiVendas.Models;

namespace ApiVendas.Repositories.Interfaces
{
    public interface IProdutoRepository
    {
        Task<Produto> AdicionarAsync(Produto produto);
        Task<IEnumerable<Produto>> ListarAsync();
        Task<Produto?> ObterPorIdAsync(int id);
    }
}
