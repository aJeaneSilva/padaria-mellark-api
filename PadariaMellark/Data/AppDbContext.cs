using Microsoft.EntityFrameworkCore;
using PadariaMellark.Models;

namespace PadariaMellark.Data
{
        public class AppDbContext : DbContext
        {
            public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
            {
            }
            public DbSet<Categoria> Categorias { get; set; }
            public DbSet<Produto> Produtos { get; set; }
            public DbSet<Usuario> Usuarios { get; set; }
        }
    }