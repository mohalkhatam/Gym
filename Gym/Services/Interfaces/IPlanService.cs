using Gym.ViewModel.Plan;
using Gym.Views.Plan;

namespace Gym.Services.Interfaces
{
    public interface IPlanService
    {
        Task<IEnumerable<PlanViewModel>> GetAllPlanAsync(CancellationToken ct = default);
        Task<EditPlanViewModel?> GetPlanToUpdateAsync(int id , CancellationToken ct = default);
        Task<bool> UpdatePlanAsync(int id,EditPlanViewModel plan,CancellationToken ct = default);
        Task<bool> ToggleActivationAsync(int id, CancellationToken ct);
    }
}
