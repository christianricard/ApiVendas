using ApiVendas.DTOs.Auth;
using ApiVendas.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ApiVendas.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _service;

        public AuthController(IAuthService service)
        {
            _service = service;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDto dto)
        {
            await _service.RegistrarAsync(dto.Email, dto.Senha);
            return Ok("Usuário criado com sucesso");
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            var result = await _service.LoginAsync(dto.Email, dto.Senha);
            return Ok(result);
        }
    }
}
