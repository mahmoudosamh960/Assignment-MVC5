using Assignment_MVC5.Data;
using Assignment_MVC5.Models;
using Microsoft.EntityFrameworkCore;

namespace Assignment_MVC5.Repositories
{
    public class TrainerRepository : ITrainerRepository
    {
        private readonly GymDbContext _dbContext;

        public TrainerRepository(GymDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public IEnumerable<Trainer> GetAll()
        {
            return _dbContext.Trainers
                .AsNoTracking()
                .ToList();
        }

        public Trainer? GetById(int id)
        {
            return _dbContext.Trainers
                .Include(t => t.Sessions)
                .FirstOrDefault(t => t.Id == id);
        }

        public void Add(Trainer trainer)
        {
            _dbContext.Trainers.Add(trainer);
            _dbContext.SaveChanges();
        }

        public void Update(Trainer trainer)
        {
            _dbContext.Trainers.Update(trainer);
            _dbContext.SaveChanges();
        }

        public void Delete(Trainer trainer)
        {
            _dbContext.Trainers.Remove(trainer);
            _dbContext.SaveChanges();
        }

        public bool EmailExists(string email, int? excludeId = null)
        {
            return _dbContext.Trainers.Any(t => t.Email == email && (!excludeId.HasValue || t.Id != excludeId.Value));
        }

        public bool PhoneExists(string phone, int? excludeId = null)
        {
            return _dbContext.Trainers.Any(t => t.Phone == phone && (!excludeId.HasValue || t.Id != excludeId.Value));
        }

        public bool HasSessions(int trainerId)
        {
            // Session 04 delete page: any sessions on record (past or upcoming)
            return _dbContext.Sessions.Any(s => s.TrainerId == trainerId);
        }
    }
}
