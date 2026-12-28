using Assignment_MVC5.Models;

namespace Assignment_MVC5.Repositories
{
    public interface IPlanRepository
    {
        IEnumerable<Plan> GetAll();

        Plan? GetById(int id);

        void Update(Plan plan);

        bool HasActiveOrUpcomingMemberships(int planId);
    }
}

