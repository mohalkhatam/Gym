using Gym.Context;
using Gym.Entities;
using Gym.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Gym.Classes
{
    public class MemberRepository : IMemberRepository
    {
        private readonly GymDbContext dbContext;

        public MemberRepository(GymDbContext dbContext)
        {
            this.dbContext = dbContext;
        }
        public async Task<IEnumerable<Member>> GetAllAsync(CancellationToken ct = default)
        {
            return await dbContext.Member.AsNoTracking().ToListAsync();
        }

        public async Task<Member?> GetAsyncById(int id, CancellationToken ct = default)
        {
            return await dbContext.Member.FindAsync(id, ct);
        }
    }
}
