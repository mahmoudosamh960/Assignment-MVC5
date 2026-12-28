using Assignment_MVC5.Models;

namespace Assignment_MVC5.Repositories
{
    public interface ISessionRepository : IGenericRepository<Session>
    {
        IEnumerable<Session> GetAllWithTrainer();

        bool TrainerHasOverlap(int trainerId, DateTime start, DateTime end, int? excludeId = null);
    }
}

