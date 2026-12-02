using PadariaMellark.DTOs;

namespace PadariaMellark.Services
{
    public interface IProdutoService
    {   Task<IEnumerable<ProdutoDTO>> Get();
        Task<ProdutoDTO?> Get(int id);
        Task<ProdutoDTO> Add(ProdutoDTO dto);
        Task<bool> Update(int id, ProdutoDTO dto);
        Task<bool> Delete(int id);

    }
}
