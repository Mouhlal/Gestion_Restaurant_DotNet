using Microsoft.EntityFrameworkCore;
using WebApplication1.Models;

namespace WebApplication1.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Plat> Plats { get; set; } = null!;
        public DbSet<Serveur> Serveurs { get; set; } = null!;
        public DbSet<Commande> Commandes { get; set; } = null!;
    }
}
