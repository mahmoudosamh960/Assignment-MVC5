using Assignment_MVC5.Data;
using Assignment_MVC5.Models;
using Microsoft.EntityFrameworkCore;

namespace Assignment_MVC5.Repositories
{
    public class SessionRepository : GenericRepository<Session>, ISessionRepository
    {
        public SessionRepository(GymDbContext dbContext) : base(dbContext)
        {
        }

        public IEnumerable<Session> GetAllWithTrainer()
        {
            return _dbContext.Sessions
                .Include(s => s.Trainer)
                .AsNoTracking()
                .OrderBy(s => s.StartDate)
                .ToList();
        }

        public override Session? GetById(int id)
        {
            return _dbContext.Sessions
                .Include(s => s.Trainer)
                .FirstOrDefault(s => s.Id == id);
        }

        public bool TrainerHasOverlap(int trainerId, DateTime start, DateTime end, int? excludeId = null)
        {
            return _dbContext.Sessions.Any(s =>
                s.TrainerId == trainerId &&
                (!excludeId.HasValue || s.Id != excludeId.Value) &&
                s.StartDate < end &&
                start < s.EndDate);
        }
    }
}

