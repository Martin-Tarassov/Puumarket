using Microsoft.EntityFrameworkCore;
using PuuMarket.Models;
using System.Reflection.Emit;

namespace PuuMarket.Data
{
    // Andmebaasi kontekst - ühendab rakenduse andmebaasiga
    public class PuuMarketContext : DbContext
    {
        // Konstruktor, mis võtab andmebaasi seadistused
        public PuuMarketContext(DbContextOptions<PuuMarketContext> options) : base(options)
        {
        }

        public DbSet<Product> Products { get; set; }

        // Töötajate tabel
        public DbSet<Worker> Workers { get; set; }

        // Andmemudeli konfigureerimine
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            modelBuilder.Entity<Product>().ToTable("Product");

            modelBuilder.Entity<Worker>().ToTable("Worker");
        }
    }
}