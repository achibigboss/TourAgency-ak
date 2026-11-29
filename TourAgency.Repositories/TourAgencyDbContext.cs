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
        modelBuilder.Entity<Country>(e =>
        {
            e.HasKey(x => x.CountryId);
            e.Property(x => x.CountryName).IsRequired().HasMaxLength(100);
            e.HasIndex(x => x.CountryName).IsUnique();
        });

        modelBuilder.Entity<City>(e =>
        {
            e.HasKey(x => x.CityId);
            e.Property(x => x.CityName).IsRequired().HasMaxLength(100);
        });

        modelBuilder.Entity<Hotel>(e =>
        {
            e.HasKey(x => x.HotelId);
            e.Property(x => x.HotelName).IsRequired().HasMaxLength(100);
            e.Property(x => x.ExtraServices).HasMaxLength(500);
            e.Property(x => x.PricePerDay).HasPrecision(10, 2);
        });

        modelBuilder.Entity<Tour>(e =>
        {
            e.HasKey(x => x.TourId);
            e.Property(x => x.TourName).IsRequired().HasMaxLength(150);
            e.Property(x => x.TourCode).IsRequired().HasMaxLength(5).IsFixedLength().IsUnicode(false);
            e.HasIndex(x => x.TourCode).IsUnique();
            e.Property(x => x.TotalPrice).HasPrecision(10, 2);
        });

        modelBuilder.Entity<TourCity>(e =>
        {
            e.HasKey(x => x.TourCityId);
            e.HasIndex(x => new { x.TourId, x.CityId }).IsUnique();
        });

        modelBuilder.Entity<Tourist>(e =>
        {
            e.HasKey(x => x.TouristId);
            e.Property(x => x.FirstName).IsRequired().HasMaxLength(50);
            e.Property(x => x.LastName).IsRequired().HasMaxLength(50);
            e.Property(x => x.PersonalNumber).IsRequired().HasMaxLength(11).IsFixedLength().IsUnicode(false);
            e.HasIndex(x => x.PersonalNumber).IsUnique();
            e.Property(x => x.Phone).IsRequired().HasMaxLength(30);
            e.Property(x => x.BirthDate).HasColumnType("date");
        });

        modelBuilder.Entity<TouristTour>(e =>
        {
            e.HasKey(x => x.TripId);
            e.Property(x => x.DepartureDate).HasColumnType("date");
            e.Property(x => x.ArrivalDate).HasColumnType("date");
        });
    }
}
