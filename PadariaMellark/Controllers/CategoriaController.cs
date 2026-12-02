using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PadariaMellark.DTOs;
using PadariaMellark.Models;
using PadariaMellark.Repository;

namespace PadariaMellark.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoriaController : ControllerBase
    {
        private readonly ICategoriaRepository _categoriaRepository;

        public CategoriaController(ICategoriaRepository categoriaRepository)
        {
            _categoriaRepository = categoriaRepository;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var categorias = await _categoriaRepository.Get();
            var resultado = categorias.Select(c => new CategoriaDTO
            {
                Id = c.Id,
                Nome = c.Nome,
                Descricao = c.Descricao
            });

            return Ok(resultado);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> Get(int id)
        {
            var categoria = await _categoriaRepository.Get(id);
            if (categoria == null)
                return NotFound(new { mensagem = "Categoria não encontrada." });

            return Ok(new CategoriaDTO
            {
                Id = categoria.Id,
                Nome = categoria.Nome,
                Descricao = categoria.Descricao
            });
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Post([FromBody] CategoriaDTO dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Nome))
                return BadRequest(new { mensagem = "O nome da categoria é obrigatório." });

            var novaCategoria = new Categoria
            {
                Nome = dto.Nome.Trim(),
                Descricao = dto.Descricao.Trim()
            };

            var criada = await _categoriaRepository.Add(novaCategoria);
            dto.Id = criada.Id;

            return CreatedAtAction(nameof(Get), new { id = criada.Id }, dto);
        }

        [HttpPut("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Put(int id, [FromBody] CategoriaDTO dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Nome))
                return BadRequest(new { mensagem = "O nome da categoria é obrigatório." });

            var existente = await _categoriaRepository.Get(id);
            if (existente == null)
                return NotFound(new { mensagem = "Categoria não encontrada." });

            existente.Nome = dto.Nome.Trim();
            existente.Descricao = dto.Descricao.Trim();

            await _categoriaRepository.Update(existente);
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var existente = await _categoriaRepository.Get(id);
            if (existente == null)
                return NotFound(new { mensagem = "Categoria não encontrada." });

            await _categoriaRepository.Delete(existente);
            return NoContent();
        }
    }
}