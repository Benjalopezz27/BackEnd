using tp2_BackEnd.Modelos;


namespace tp2_BackEnd.Repositories
{
    public interface IArticuloRepositorio
    {
        Task<IEnumerable<Articulo>> GetAllAsync();
        Task<Articulo?> GetByIdAsync(int id);
        Task<Articulo> AddAsync(Articulo articulo);
        Task<bool> UpdateAsync(Articulo articulo);
        Task<bool> DeleteAsync(int id);
    }
}
