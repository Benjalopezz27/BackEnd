using ArticulosAPI.Modelos;
using Microsoft.EntityFrameworkCore;

namespace tp2_BackEnd.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {

        }

        public DbSet<Articulo> Articulos { get; set; }
    }
}