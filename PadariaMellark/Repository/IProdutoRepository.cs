using PadariaMellark.Models;

namespace PadariaMellark.Repository
{
    public interface IProdutoRepository
    {
        Task<IEnumerable<Produto>> Get();
        Task<Produto?> Get(int id);
        Task<Produto> Add(Produto produto);
        Task Update(Produto produto);
        Task Delete(Produto produto);
    }
}
