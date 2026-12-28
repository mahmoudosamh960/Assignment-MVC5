using Assignment_MVC5.Models;

namespace Assignment_MVC5.Repositories
{
    public interface IMembershipRepository : IGenericRepository<Membership>
    {
        IEnumerable<Membership> GetAllWithMemberAndPlan();

        Membership? GetCurrentByMemberId(int memberId);
    }
}

