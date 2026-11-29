using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TourAgency.Entities;

namespace TourAgency.Repositories.Configurations;

public class TourCityConfiguration : IEntityTypeConfiguration<TourCity>
{
    public void Configure(EntityTypeBuilder<TourCity> e)
    {
        e.HasKey(x => x.TourCityId);
        e.HasIndex(x => new { x.TourId, x.CityId }).IsUnique();
    }
}