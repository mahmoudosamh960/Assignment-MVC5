using Assignment_MVC5.Data;
using Assignment_MVC5.Models;
using Microsoft.EntityFrameworkCore;

namespace Assignment_MVC5.Repositories
{
    public class MembershipRepository : GenericRepository<Membership>, IMembershipRepository
    {
        public MembershipRepository(GymDbContext dbContext) : base(dbContext)
        {
        }

        public IEnumerable<Membership> GetAllWithMemberAndPlan()
        {
            return _dbContext.Memberships
                .Include(m => m.Member)
                .Include(m => m.Plan)
                .AsNoTracking()
                .OrderByDescending(m => m.StartDate)
                .ToList();
        }

        public Membership? GetCurrentByMemberId(int memberId)
        {
            return _dbContext.Memberships
                .Where(m => m.MemberId == memberId && m.EndDate > DateTime.Now)
                .OrderByDescending(m => m.EndDate)
                .FirstOrDefault();
        }
    }
}

