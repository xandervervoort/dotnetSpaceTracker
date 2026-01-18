using System.Diagnostics;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SpaceSystem.BL.Domain;

namespace SpaceSystem.DAL.EF;

public class PlanetDbContext : DbContext

{
    public DbSet<Planet> Planets { get; set; }
    public DbSet<Satellite> Satellites { get; set; }
    public DbSet<Observation> Observations { get; set; }
    public DbSet<Manufacturer> Manufacturers { get; set; }
    public PlanetDbContext(DbContextOptions options) : base(options) {}

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlite("Data Source=../../../../space.db");
        }

        optionsBuilder.LogTo(message => Debug.WriteLine(message), LogLevel.Information);
    }

    public bool CreateDatabase(bool toBeDeleted)
    {
        if (toBeDeleted)
        {
            Database.EnsureDeleted();
        }

        return Database.EnsureCreated();
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Satellite <-> Manufacturer
        modelBuilder.Entity<Manufacturer>()
            .HasMany(m => m.ProducedSatellites)
            .WithOne(s => s.Manufacturer)
            .IsRequired();
        
        // Observation <-> Satellite
        modelBuilder.Entity<Observation>()
            .HasOne(o => o.Satellite)
            .WithMany(s => s.Observations)
            .IsRequired();
        
        // Planet <-> Observation
        modelBuilder.Entity<Observation>()
            .HasOne(o => o.Planet)
            .WithMany(p => p.Observations)
            .IsRequired();
    }
}