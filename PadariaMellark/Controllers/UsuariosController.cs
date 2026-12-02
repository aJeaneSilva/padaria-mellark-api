using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PadariaMellark.Data;
using PadariaMellark.DTOs;

namespace PadariaMellark.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")]
    public class UsuariosController : ControllerBase
    {
        private readonly AppDbContext _context;

        public UsuariosController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> ListarUsuarios()
        {
            var usuarios = await _context.Usuarios
                .AsNoTracking()
                .OrderBy(u => u.Id)
                .Select(u => new
                {
                    u.Id,
                    u.NomeUsuario,
                    u.Role
                })
                .ToListAsync();

            return Ok(usuarios);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> ObterUsuario(int id)
        {
            var usuario = await _context.Usuarios
                .AsNoTracking()
                .Where(u => u.Id == id)
                .Select(u => new
                {
                    u.Id,
                    u.NomeUsuario,
                    u.Role
                })
                .FirstOrDefaultAsync();

            if (usuario == null)
                return NotFound(new { mensagem = "Usuário não encontrado." });

            return Ok(usuario);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> AtualizarUsuario(int id, [FromBody] AtualizarUsuarioDTO dto)
        {
            if (string.IsNullOrWhiteSpace(dto.NomeUsuario))
                return BadRequest(new { mensagem = "O nome de usuário é obrigatório." });

            var usuario = await _context.Usuarios.FindAsync(id);
            if (usuario == null)
                return NotFound(new { mensagem = "Usuário não encontrado." });

            var nomeLimpo = dto.NomeUsuario.Trim();
            var roleDesejada = string.Equals(dto.Role?.Trim(), "Admin", StringComparison.OrdinalIgnoreCase)
                ? "Admin"
                : "Cliente";

            var nomeEmUso = await _context.Usuarios
                .AnyAsync(u => u.Id != id && u.NomeUsuario.ToLower() == nomeLimpo.ToLower());

            if (nomeEmUso)
                return Conflict(new { mensagem = "Esse nome de usuário já está em uso." });

            if (roleDesejada == "Admin")
            {
                var outroAdminExiste = await _context.Usuarios
                    .AnyAsync(u => u.Role == "Admin" && u.Id != id);

                if (outroAdminExiste)
                    return BadRequest(new { mensagem = "Deve existir apenas um usuário Admin cadastrado." });
            }
            else if (string.Equals(usuario.Role, "Admin", StringComparison.OrdinalIgnoreCase))
            {
                var totalAdmins = await _context.Usuarios.CountAsync(u => u.Role == "Admin");
                if (totalAdmins <= 1)
                    return BadRequest(new { mensagem = "Não é possível remover o perfil Admin do único administrador." });
            }

            usuario.NomeUsuario = nomeLimpo;
            usuario.Role = roleDesejada;
            usuario.Senha = "123456";

            await _context.SaveChangesAsync();

            return Ok(new
            {
                usuario.Id,
                usuario.NomeUsuario,
                usuario.Role,
                mensagem = "Usuário atualizado com sucesso."
            });
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> ExcluirUsuario(int id)
        {
            var usuario = await _context.Usuarios.FindAsync(id);
            if (usuario == null)
                return NotFound(new { mensagem = "Usuário não encontrado." });

            if (string.Equals(usuario.Role, "Admin", StringComparison.OrdinalIgnoreCase))
                return BadRequest(new { mensagem = "Não é possível excluir o usuário Admin." });

            _context.Usuarios.Remove(usuario);
            await _context.SaveChangesAsync();

            return Ok(new { mensagem = "Usuário removido com sucesso." });
        }
    }
}