using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PadariaMellark.DTOs;
using PadariaMellark.Services;

namespace PadariaMellark.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProdutosController : ControllerBase
    {
        private readonly IProdutoService _produtoService;

        public ProdutosController(IProdutoService produtoService)
        {
            _produtoService = produtoService;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var produtos = await _produtoService.Get();
            return Ok(produtos);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> Get(int id)
        {
            var produto = await _produtoService.Get(id);
            if (produto == null)
                return NotFound(new { mensagem = "Produto da Padaria Mellark não encontrado." });

            return Ok(produto);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Post([FromBody] ProdutoDTO dto)
        {
            try
            {
                var criado = await _produtoService.Add(dto);
                return CreatedAtAction(nameof(Get), new { id = criado.Id }, criado);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { mensagem = ex.Message });
            }
        }

        [HttpPut("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Put(int id, [FromBody] ProdutoDTO dto)
        {
            try
            {
                var atualizado = await _produtoService.Update(id, dto);
                if (!atualizado)
                    return NotFound(new { mensagem = "Produto não encontrado para atualização." });

                return NoContent();
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { mensagem = ex.Message });
            }
        }

        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var removido = await _produtoService.Delete(id);
            if (!removido)
                return NotFound(new { mensagem = "Produto não encontrado para exclusão." });

            return NoContent();
        }
    }
}