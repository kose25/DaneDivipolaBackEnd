using DaneDivipola.Models;
using Microsoft.EntityFrameworkCore;

namespace DaneDivipola.Context
{
    public class DaneContext : DbContext
    {

        public DaneContext(DbContextOptions<DaneContext> options) : base(options) {

        }

        public DbSet<TipoDominio> TipoDominios { get; set; }
        public DbSet<Dominio> Dominios { get; set; }
        public DbSet<Lugar> Lugares { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            
        }
    }
}
