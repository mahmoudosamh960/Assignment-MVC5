using Assignment_MVC5.Data;
using Assignment_MVC5.Models;
using Microsoft.EntityFrameworkCore;

namespace Assignment_MVC5.Repositories
{
    public class PlanRepository : IPlanRepository
    {
        private readonly GymDbContext _dbContext;

        public PlanRepository(GymDbContext dbContext)
        {
            _dbContext = dbContext;
        }

       
        public IEnumerable<Plan> GetAll()
        {
            
            return _dbContext.Plans
                .AsNoTracking()
                .ToList();
        }

        public Plan? GetById(int id)
        {
            return _dbContext.Plans.Find(id);
        }

        public void Update(Plan plan)
        {
            _dbContext.Plans.Update(plan);
            _dbContext.SaveChanges();
        }

        public bool HasActiveOrUpcomingMemberships(int planId)
        {
            return _dbContext.Memberships.Any(m => m.PlanId == planId && m.EndDate > DateTime.Now);
        }
    }
}
