
using tp2_BackEnd.Data;
using tp2_BackEnd.Modelos;
using tp2_BackEnd.Repositories;

namespace tp2_BackEnd.Repositories
{
    public class ArticuloRepositorio : IArticuloRepositorio
    {
        private readonly ApplicationDbContext _db;

        public ArticuloRepositorio(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task<IEnumerable<Articulo>> GetAllAsync()
        {
            return await _db.Articulos.AsNoTracking().ToListAsync();
        }

        public async Task<Articulo?> GetByIdAsync(int id)
        {
            return await _db.Articulos.FindAsync(id);
        }

        public async Task<Articulo> AddAsync(Articulo articulo)
        {
            _db.Articulos.Add(articulo);
            await _db.SaveChangesAsync();
            return articulo;
        }

        public async Task<bool> UpdateAsync(Articulo articulo)
        {
            var exists = await _db.Articulos.AnyAsync(a => a.Id == articulo.Id);
            if (!exists) return false;
            _db.Articulos.Update(articulo);
            await _db.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await _db.Articulos.FindAsync(id);
            if (entity == null) return false;
            _db.Articulos.Remove(entity);
            await _db.SaveChangesAsync();
            return true;
        }
    }
}
