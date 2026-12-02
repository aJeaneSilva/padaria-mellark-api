using PadariaMellark.DTOs;
using PadariaMellark.Models;
using PadariaMellark.Repository;

namespace PadariaMellark.Services
{
    public class ProdutoService : IProdutoService
    {
        private readonly IProdutoRepository _produtoRepository;
        private readonly ICategoriaRepository _categoriaRepository;

        public ProdutoService(IProdutoRepository produtoRepository, ICategoriaRepository categoriaRepository)
        {
            _produtoRepository = produtoRepository;
            _categoriaRepository = categoriaRepository;
        }

        public async Task<IEnumerable<ProdutoDTO>> Get()
        {
            var produtos = await _produtoRepository.Get();
            return produtos.Select(MapToDTO);
        }

        public async Task<ProdutoDTO?> Get(int id)
        {
            var produto = await _produtoRepository.Get(id);
            return produto == null ? null : MapToDTO(produto);
        }

        public async Task<ProdutoDTO> Add(ProdutoDTO dto)
        {
            ValidarDadosProduto(dto);

            var categoria = await _categoriaRepository.Get(dto.CategoriaId)
                ?? throw new ArgumentException("Categoria informada não existe.");

            var produto = new Produto
            {
                Nome = dto.Nome.Trim(),
                Sabor = dto.Sabor.Trim(),
                Preco = dto.Preco,
                Estoque = dto.Estoque,
                ReferenciaDistrito = dto.ReferenciaDistrito.Trim(),
                Ativo = dto.Ativo,
                CategoriaId = dto.CategoriaId
            };

            var criado = await _produtoRepository.Add(produto);
            criado.Categoria = categoria;
            return MapToDTO(criado);
        }

        public async Task<bool> Update(int id, ProdutoDTO dto)
        {
            ValidarDadosProduto(dto);

            var existente = await _produtoRepository.Get(id);
            if (existente == null)
                return false;

            var categoria = await _categoriaRepository.Get(dto.CategoriaId)
                ?? throw new ArgumentException("Categoria informada não existe.");

            existente.Nome = dto.Nome.Trim();
            existente.Sabor = dto.Sabor.Trim();
            existente.Preco = dto.Preco;
            existente.Estoque = dto.Estoque;
            existente.ReferenciaDistrito = dto.ReferenciaDistrito.Trim();
            existente.Ativo = dto.Ativo;
            existente.CategoriaId = dto.CategoriaId;
            existente.Categoria = categoria;

            await _produtoRepository.Update(existente);
            return true;
        }

        public async Task<bool> Delete(int id)
        {
            var existente = await _produtoRepository.Get(id);
            if (existente == null)
                return false;

            await _produtoRepository.Delete(existente);
            return true;
        }

        private static void ValidarDadosProduto(ProdutoDTO dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Nome))
                throw new ArgumentException("O nome do pão ou bolo é obrigatório.");

            if (dto.Preco <= 0)
                throw new ArgumentException("O preço deve ser maior que zero.");

            if (dto.Estoque < 0)
                throw new ArgumentException("O estoque não pode ser negativo.");
        }

        private static ProdutoDTO MapToDTO(Produto produto)
        {
            return new ProdutoDTO
            {
                Id = produto.Id,
                Nome = produto.Nome,
                Sabor = produto.Sabor,
                Preco = produto.Preco,
                Estoque = produto.Estoque,
                ReferenciaDistrito = produto.ReferenciaDistrito,
                Ativo = produto.Ativo,
                CategoriaId = produto.CategoriaId,
                CategoriaNome = produto.Categoria?.Nome
            };
        }
    }
}