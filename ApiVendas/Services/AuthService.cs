using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using ApiVendas.Data;
using ApiVendas.Models;
using ApiVendas.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;

namespace ApiVendas.Services
{
    public class AuthService : IAuthService
    {
        private readonly AppDbContext _context;
        private readonly PasswordHasher<Usuario> _hasher;
        private readonly IConfiguration _configuration;



        public AuthService(AppDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
            _hasher = new PasswordHasher<Usuario>();
        }


        public async Task RegistrarAsync(string email, string senha)
        {
            if (await _context.Usuarios.AnyAsync(u => u.Email == email))
                throw new Exception("Usuário já existe");

            var usuario = new Usuario
            {
                Email = email
            };

            usuario.SenhaHash = _hasher.HashPassword(usuario, senha);

            _context.Usuarios.Add(usuario);
            await _context.SaveChangesAsync();
        }

        public async Task<string> LoginAsync(string email, string senha)
        {
            var usuario = await _context.Usuarios
                .FirstOrDefaultAsync(u => u.Email == email);

            if (usuario == null)
                throw new Exception("Usuário ou senha inválidos");

            var result = _hasher.VerifyHashedPassword(
                usuario,
                usuario.SenhaHash,
                senha
            );

            if (result == PasswordVerificationResult.Failed)
                throw new Exception("Usuário ou senha inválidos");

            return "OK";
        }
    }
}
