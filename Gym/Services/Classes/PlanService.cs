using Gym.Entities;
using Gym.Repositories.Interfaces;
using Gym.Services.Interfaces;
using Gym.ViewModel.Plan;
using Gym.Views.Plan;

namespace Gym.Services.Classes
{
    public class PlanService : IPlanService
    {
        private readonly IGenericRepository<Plan> planRepo;
        private readonly IGenericRepository<MemberShip> memberRepo;

        public PlanService(
            IGenericRepository<Plan> planRepo,
            IGenericRepository<MemberShip> memberRepo)
        {
            this.planRepo = planRepo;
            this.memberRepo = memberRepo;
        }
        public async Task<IEnumerable<PlanViewModel>> GetAllPlanAsync(CancellationToken ct)
        {
            var plans = await planRepo.GetAllAsync(ct);
            var planVM = plans.Select(P => new PlanViewModel
            {
                Id = P.Id,
                Name = P.Name,
                Price = P.Price,
                Description = P.Description,
                DurationDays = P.DurationDays,
                IsActive = P.IsActive
            });
            return planVM;
        }

        public async Task<EditPlanViewModel?> GetPlanToUpdateAsync(int id, CancellationToken ct = default)
        {
            var plan = await planRepo.GetByIdAsync(id, ct);
            if (plan is null || !plan.IsActive) return null;
            var HasMembership = await memberRepo
                .AnyAsync(m => m.PlanId == id && m.EndDate > DateTime.Now, ct);
            if (HasMembership) return null;
            EditPlanViewModel PlanVm = new EditPlanViewModel
            {
                Name = plan.Name,
                Price = plan.Price,
                Description = plan.Description,
                DurationDays = plan.DurationDays
            };
            return PlanVm;
        }

       

        public async Task<bool> UpdatePlanAsync(int id, EditPlanViewModel plan, CancellationToken ct = default)
        {
            var planDB = await planRepo.GetByIdAsync(id);
            if (planDB is null || !planDB.IsActive) return false;
            var HasMembership = await memberRepo
                .AnyAsync(m => m.PlanId == id && m.EndDate > DateTime.Now, ct);
            if (HasMembership) return false;
            planDB.Price = plan.Price;
            planDB.Description = plan.Description;
            planDB.DurationDays = plan.DurationDays;
            planDB.UpdatedAt = DateTime.Now;
            var result = await planRepo.SaveChangesAsync(ct);
            if (result > 0) return true;
            return false;
        }
        public async Task<bool> ToggleActivationAsync(int id, CancellationToken ct)
        {
            var plan = await planRepo.GetByIdAsync(id, ct);
            if (plan is null) return false;
            var HasMemberShip = await memberRepo.AnyAsync(M => M.PlanId == id && M.EndDate > DateTime.Now, ct);
            if (HasMemberShip) return false;
            plan.IsActive = !plan.IsActive;
            plan.UpdatedAt = DateTime.Now;
            return await planRepo.SaveChangesAsync(ct) > 0;
        }
    }

}
