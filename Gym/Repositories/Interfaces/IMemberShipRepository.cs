using System.Linq.Expressions;
using Gym.Entities;

namespace Gym.Repositories.Interfaces
{
    public interface IMemberShipRepository 
    {
        Task<bool> AnyAsync(Expression<Func<MemberShip, bool>> expression, CancellationToken ct);
    }
}
