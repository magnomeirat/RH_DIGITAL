using API_RH_DIGITAL.Models.Classes;
using API_RH_DIGITAL.Models.Contexto;
using API_RH_DIGITAL.Models.Dtos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace API_RH_DIGITAL.Controllers
{
    public class AuthController : Controller
    {
        private readonly AppDbContext _context;
        private readonly string _jwtKey;
        public AuthController(AppDbContext context)
        {
            _context = context;
            _jwtKey = Settings.SecretKey;
        }

        [HttpPost("/login")]
        public IActionResult Login([FromBody] DtoLogin login)
        {

            if (string.IsNullOrEmpty(login.Usuario) || string.IsNullOrEmpty(login.Senha))
                return BadRequest(new { Resposta = "Usuário ou senha não informados" });

            var usuario = _context.Usuarios.Include(u => u.Empresa)
                .FirstOrDefault(u => u.Usuarioo == login.Usuario && u.Senha == login.Senha);

            if (usuario == null)
                return Unauthorized(new { Resposta = "Usuário ou senha inválidos" });

            // Gerar claims com dados do usuário
            var claims = new[]
            {                new Claim(JwtRegisteredClaimNames.Sub, usuario.Id.ToString()),
                new Claim("nome", usuario.Nome),
                new Claim("email", usuario.Email),
                new Claim("usuario", usuario.Usuarioo),
                new Claim("empresa", usuario.Empresa?.Id.ToString()),
                new Claim(ClaimTypes.Role, usuario.Perfil )

            };


            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtKey));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var token = new JwtSecurityToken(
                expires: DateTime.UtcNow.AddHours(8), // expira em 8h
                claims: claims,
                signingCredentials: creds
            );

            var tokenString = new JwtSecurityTokenHandler().WriteToken(token);

            var usuarioDto = new UsuarioLoginDto
            {
                Id = usuario.Id,
                Nome = usuario.Nome,
                Email = usuario.Email,
                Perfil = usuario.Perfil,
                EmpresaId = usuario.Empresa.Id,
                EmpresaNome = usuario.Empresa.RazaoSocial
            };

            return Ok(new
            {
                Resposta = "OK",
                Token = tokenString,
                Usuario = usuarioDto
            });


        }
    }
}
