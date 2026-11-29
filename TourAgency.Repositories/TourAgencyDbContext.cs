using Microsoft.EntityFrameworkCore;
using TourAgency.Entities;

namespace TourAgency.Repositories;

public class TourAgencyDbContext : DbContext
{
    public DbSet<City> City { get; set; } = null!;
    public DbSet<Country> Country { get; set; } = null!;
    public DbSet<Hotel> Hotels { get; set; } = null!;
    public DbSet<Tour> Tour { get; set; } = null!;
    public DbSet<TourCity> TourCity { get; set; } = null!;
    public DbSet<Tourist> Tourist { get; set; } = null!;
    public DbSet<TouristTour> TouristTours { get; set; } = null!;

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer("Server=DESKTOP-RA14EMS\\SQLSERVER;Database=TourAgency;Trusted_Connection=True;TrustServerCertificate=True"); // temporary hardcoded
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(TourAgencyDbContext).Assembly);
    }
}