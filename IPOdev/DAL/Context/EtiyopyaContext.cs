using IPOdev.DAL.Entities;
using Microsoft.EntityFrameworkCore;

namespace IPOdev.DAL.Context
{
    public class EtiyopyaContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("server=DESKTOP-2FD2J6K; initial Catalog=EtiyopyaDB; integrated Security=true;TrustServerCertificate=True;");
        }
        public DbSet<City> Cities { get; set; }
        public DbSet<Country> Countries { get; set; }
        public DbSet<Place> Places { get; set; }
        public DbSet<Population> Populations { get; set; }
        public DbSet<Slider> Sliders { get; set; }
        public DbSet<User> Users { get; set; }
    }
}
