using TourAgency.Entities;
using TourAgency.Repositories.Interfaces;

namespace TourAgency.Repositories.Repositories;

internal sealed class TourCityRepository : BaseRepositories<TourCity>, ITourCityRepository
{
    public TourCityRepository(TourAgencyDbContext context) : base(context)
    {
    }
}