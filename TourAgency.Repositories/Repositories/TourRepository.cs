using TourAgency.Entities;
using TourAgency.Repositories.Interfaces;

namespace TourAgency.Repositories.Repositories;

internal sealed class TourRepository : BaseRepositories<Tour>, ITourRepository
{
    public TourRepository(TourAgencyDbContext context) : base(context)
    {
    }
}