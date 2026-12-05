using Gym.Repositories.Interfaces;
using Gym.Entities;
using Gym.Context;
using Microsoft.EntityFrameworkCore;
namespace Gym.Classes
{
    public class PlanRepository : IPlanRepository
    {
        private readonly GymDbContext dbContext;
        public PlanRepository(GymDbContext dbcontext) { 
             this.dbContext = dbcontext;
        }

        public async Task<Plan?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            return await dbContext.Plan.FindAsync([id], cancellationToken:ct);
        }

        public async Task<int> UpdateAsync(CancellationToken ct = default)
        {
            try
            {
                return await dbContext.SaveChangesAsync(ct);
            }
            catch(Exception ex)
            {
                Console.WriteLine($"Error updating plan: {ex.Message}");
                return 0;
            }
        }

        async Task <IEnumerable<Plan>> IPlanRepository.GetAllAsync(CancellationToken ct)
        {
            return await dbContext.Plan.AsNoTracking().ToListAsync();  
        }
    }
}
