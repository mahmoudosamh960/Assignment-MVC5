using Assignment_MVC5.Data;
using Assignment_MVC5.Models;
using Microsoft.EntityFrameworkCore;

namespace Assignment_MVC5.Repositories
{
    public class MemberRepository : IMemberRepository
    {
        private readonly GymDbContext _dbContext;

        public MemberRepository(GymDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public IEnumerable<Member> GetAll()
        {
            return _dbContext.Members
                .AsNoTracking()
                .ToList();
        }

        public Member? GetById(int id)
        {
            return _dbContext.Members
                .Include(m => m.Memberships)
                .ThenInclude(ms => ms.Plan)
                .FirstOrDefault(m => m.Id == id);
        }

        public void Add(Member member)
        {
            _dbContext.Members.Add(member);
            _dbContext.SaveChanges();
        }

        public void Update(Member member)
        {
            _dbContext.Members.Update(member);
            _dbContext.SaveChanges();
        }

        public void Delete(Member member)
        {
            _dbContext.Members.Remove(member);
            _dbContext.SaveChanges();
        }

        public bool EmailExists(string email, int? excludeId = null)
        {
            return _dbContext.Members.Any(m => m.Email == email && (!excludeId.HasValue || m.Id != excludeId.Value));
        }

        public bool PhoneExists(string phone, int? excludeId = null)
        {
            return _dbContext.Members.Any(m => m.Phone == phone && (!excludeId.HasValue || m.Id != excludeId.Value));
        }
    }
}

