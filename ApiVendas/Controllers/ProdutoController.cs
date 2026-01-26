using Microsoft.AspNetCore.Authorization;
using ApiVendas.DTOs.Produto;
using ApiVendas.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ApiVendas.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class ProdutoController : ControllerBase
    {
    

        private readonly IProdutoService _service;

        public ProdutoController(IProdutoService service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] ProdutoCreateDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var criado = await _service.CriarAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = criado.Id }, criado);
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            return Ok(await _service.ListarAsync());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var produto = await _service.ObterPorIdAsync(id);
            if (produto == null)
                return NotFound();

            return Ok(produto);
        }
    }
}
