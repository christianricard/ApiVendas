using ApiVendas.DTOs.Produto;
using ApiVendas.Models;
using ApiVendas.Repositories.Interfaces;
using ApiVendas.Services.Interfaces;

namespace ApiVendas.Services
{
    public class ProdutoService : IProdutoService
    {
        private readonly IProdutoRepository _repository;

        public ProdutoService(IProdutoRepository repository)
        {
            _repository = repository;
        }

        public async Task<ProdutoResponseDto> CriarAsync(ProdutoCreateDto dto)
        {
            var produto = new Produto
            {
                Nome = dto.Nome,
                Preco = dto.Preco
            };

            var criado = await _repository.AdicionarAsync(produto);

            return new ProdutoResponseDto
            {
                Id = criado.Id,
                Nome = criado.Nome,
                Preco = criado.Preco
            };
        }

        public async Task<IEnumerable<ProdutoResponseDto>> ListarAsync()
        {
            var produtos = await _repository.ListarAsync();

            return produtos.Select(p => new ProdutoResponseDto
            {
                Id = p.Id,
                Nome = p.Nome,
                Preco = p.Preco
            });
        }

        public async Task<ProdutoResponseDto?> ObterPorIdAsync(int id)
        {
            var produto = await _repository.ObterPorIdAsync(id);
            if (produto == null) return null;

            return new ProdutoResponseDto
            {
                Id = produto.Id,
                Nome = produto.Nome,
                Preco = produto.Preco
            };
        }
    }
}
