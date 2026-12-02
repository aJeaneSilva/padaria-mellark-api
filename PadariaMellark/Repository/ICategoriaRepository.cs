using PadariaMellark.Models;

namespace PadariaMellark.Repository
{
    public interface ICategoriaRepository
    {   Task<IEnumerable<Categoria>> Get();
        Task<Categoria?> Get(int id);
        Task<Categoria> Add(Categoria categoria);
        Task Update(Categoria categoria);
        Task Delete(Categoria categoria);

    }
}
