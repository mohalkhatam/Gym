using Gym.Entities;
using Gym.Repositories.Interfaces;
using System.Linq.Expressions;
using Gym.Context;
using Microsoft.EntityFrameworkCore;
namespace Gym.Classes
{
    public class MemberShipRepository : IMemberShipRepository
    {
        private readonly GymDbContext dbContext;
        public MemberShipRepository(GymDbContext dbContext)
        {
            this.dbContext = dbContext;
        }
        public async Task<bool> AnyAsync(Expression<Func<MemberShip, bool>> expression, CancellationToken ct)
        {
            return await dbContext.MemberShip.AnyAsync(expression, ct);
        }
    }
}
