using Gym.Entities;

namespace Gym.Repositories.Interfaces
{
    public interface IMemberRepository
    {
        Task<IEnumerable<Member>> GetAllAsync(CancellationToken ct = default);
        Task<Member?> GetAsyncById(int id, CancellationToken ct = default);
    }
}
