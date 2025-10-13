using CityService.Data;
using CityService.Entities;
using CityService.Repositories.Interfaces;

namespace CityService.Repositories
{
    public class CityRepository : GenericRepository<City>, ICityRepository
    {
        public CityRepository(AppDbContext context) : base(context)
        {
        }
    }
}
