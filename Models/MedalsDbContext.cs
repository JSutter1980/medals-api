using Microsoft.EntityFrameworkCore;
using MedalsApi.Models;

namespace MedalsApi.Data;

public class MedalsDbContext(DbContextOptions<MedalsDbContext> options) : DbContext(options)
{
    public DbSet<Country> Countries => Set<Country>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Unique country name
        modelBuilder.Entity<Country>()
            .HasIndex(c => c.Name)
            .IsUnique();

        // Seed data – gives the app something to display on first run
        modelBuilder.Entity<Country>().HasData(
            new Country { Id = 1, Name = "United States", Gold = 40, Silver = 44, Bronze = 42 },
            new Country { Id = 2, Name = "China",         Gold = 38, Silver = 32, Bronze = 18 },
            new Country { Id = 3, Name = "Great Britain", Gold = 22, Silver = 21, Bronze = 22 },
            new Country { Id = 4, Name = "Australia",     Gold = 18, Silver = 19, Bronze = 16 }
        );
    }
}