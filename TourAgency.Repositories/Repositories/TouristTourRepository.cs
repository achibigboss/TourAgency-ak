using TourAgency.Entities;
using TourAgency.Repositories.Interfaces;

namespace TourAgency.Repositories.Repositories;

internal sealed class TouristTourRepository : BaseRepositories<TouristTour>, ITouristTourRepository
{
    public TouristTourRepository(TourAgencyDbContext dbContext) : base(dbContext)
    {
    }
}