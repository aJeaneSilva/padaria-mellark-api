using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using PadariaMellark.Data;
using PadariaMellark.DTOs;
using PadariaMellark.Models;

namespace PadariaMellark.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _configuration;

        private const string SenhaUnica = "123456";

        public AuthController(AppDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDTO dto)
        {
            if (string.IsNullOrWhiteSpace(dto.NomeUsuario) || string.IsNullOrWhiteSpace(dto.Senha))
                return BadRequest(new { mensagem = "Usuário e senha são obrigatórios." });

            var nomeLimpo = dto.NomeUsuario.Trim();

            var usuario = await _context.Usuarios
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.NomeUsuario == nomeLimpo);

            if (usuario == null || dto.Senha != SenhaUnica || usuario.Senha != SenhaUnica)
                return Unauthorized(new { mensagem = "Credenciais inválidas." });

            var roleNormalizada = string.Equals(usuario.Role, "Admin", StringComparison.OrdinalIgnoreCase)
                ? "Admin"
                : "Cliente";

            if (roleNormalizada == "Admin")
            {
                var totalAdmins = await _context.Usuarios.CountAsync(u => u.Role == "Admin");
                if (totalAdmins > 1)
                    return BadRequest(new { mensagem = "Deve existir apenas um usuário Admin cadastrado." });
            }

            var jwtSection = _configuration.GetSection("Jwt");
            var chave = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSection["Key"]!));
            var credenciais = new SigningCredentials(chave, SecurityAlgorithms.HmacSha256);

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
                new Claim(ClaimTypes.Name, usuario.NomeUsuario),
                new Claim(ClaimTypes.Role, roleNormalizada)
            };

            var expiracao = DateTime.UtcNow.AddHours(2);

            var tokenDescriptor = new JwtSecurityToken(
                issuer: jwtSection["Issuer"],
                audience: jwtSection["Audience"],
                claims: claims,
                expires: expiracao,
                signingCredentials: credenciais
            );

            var tokenString = new JwtSecurityTokenHandler().WriteToken(tokenDescriptor);

            return Ok(new
            {
                token = tokenString,
                usuario = usuario.NomeUsuario,
                role = roleNormalizada,
                expiraEm = expiracao
            });
        }

        [HttpPost("registrar")]
        public async Task<IActionResult> RegistrarCliente([FromBody] RegistroClienteDTO dto)
        {
            if (string.IsNullOrWhiteSpace(dto.NomeUsuario) || string.IsNullOrWhiteSpace(dto.Senha))
                return BadRequest(new { mensagem = "Usuário e senha são obrigatórios." });

            var nomeLimpo = dto.NomeUsuario.Trim();

            if (string.Equals(nomeLimpo, "admin", StringComparison.OrdinalIgnoreCase))
                return BadRequest(new { mensagem = "Não é permitido cadastrar um novo usuário Admin." });

            if (dto.Senha != SenhaUnica)
                return BadRequest(new { mensagem = "A senha deve ser a senha única da Padaria Mellark." });

            var jaExiste = await _context.Usuarios
                .AnyAsync(u => u.NomeUsuario.ToLower() == nomeLimpo.ToLower());

            if (jaExiste)
                return Conflict(new { mensagem = "Esse nome de usuário já está em uso." });

            var novoCliente = new Usuario
            {
                NomeUsuario = nomeLimpo,
                Senha = SenhaUnica,
                Role = "Cliente"
            };

            _context.Usuarios.Add(novoCliente);
            await _context.SaveChangesAsync();

            return StatusCode(StatusCodes.Status201Created, new
            {
                id = novoCliente.Id,
                usuario = novoCliente.NomeUsuario,
                role = novoCliente.Role,
                mensagem = "Conta de cliente criada com sucesso!"
            });
        }
    }
}