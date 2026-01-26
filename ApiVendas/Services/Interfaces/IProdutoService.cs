using ApiVendas.DTOs.Produto;

namespace ApiVendas.Services.Interfaces
{
    public interface IProdutoService
    {
        Task<ProdutoResponseDto> CriarAsync(ProdutoCreateDto dto);
        Task<IEnumerable<ProdutoResponseDto>> ListarAsync();
        Task<ProdutoResponseDto?> ObterPorIdAsync(int id);
    }
}
