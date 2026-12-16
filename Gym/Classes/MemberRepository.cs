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

        public async Task AddAsync(Member member, CancellationToken ct = default)
        {
            await dbContext.Member.AddAsync(member, ct);
        }

        public void Delete(Member member)
        {
            dbContext.Member.Remove(member);
        }

        public Task<int> SaveChangesAsync(CancellationToken ct = default)
        {
            return dbContext.SaveChangesAsync(ct);
        }
    }
}
