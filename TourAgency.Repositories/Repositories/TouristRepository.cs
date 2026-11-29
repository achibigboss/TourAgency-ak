using TourAgency.Entities;
using TourAgency.Repositories.Interfaces;

namespace TourAgency.Repositories.Repositories;

internal sealed class TouristRepository : BaseRepositories<Tourist>, ITouristRepository
{
    public TouristRepository(TourAgencyDbContext dbContext) : base(dbContext)
    {
    }
}