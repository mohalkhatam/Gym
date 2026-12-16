using Gym.Entities;

namespace Gym.Repositories.Interfaces
{
    public interface IMemberRepository
    {
        Task<IEnumerable<Member>> GetAllAsync(CancellationToken ct = default);
        Task<Member?> GetAsyncById(int id, CancellationToken ct = default);
        Task AddAsync(Member member, CancellationToken ct = default);
        void Delete(Member member);
        Task<int> SaveChangesAsync(CancellationToken ct = default);
    }
}
