using System.ComponentModel.DataAnnotations;

namespace ApiVendas.DTOs.Produto
{
    public class ProdutoCreateDto
    {
        [Required]
        [StringLength(100)]
        public string Nome { get; set; }

        [Range(0.01, double.MaxValue)]
        public decimal Preco { get; set; }
    }
}
