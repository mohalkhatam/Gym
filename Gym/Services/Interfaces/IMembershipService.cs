using Gym.ViewModel.Membership;

namespace Gym.Services.Interfaces;

public interface IMembershipService
{
    Task<IReadOnlyList<MembershipIndexViewModel>> GetAllMembershipsAsync(
        CancellationToken cancellationToken = default);

    Task<MembershipCreateViewModel> GetCreateModelAsync(
        int? memberId = null,
        CancellationToken cancellationToken = default);

    Task PopulateCreateOptionsAsync(
        MembershipCreateViewModel model,
        CancellationToken cancellationToken = default);

    Task<string?> CreateMembershipAsync(
        MembershipCreateViewModel model,
        CancellationToken cancellationToken = default);

    Task<bool> CancelMembershipAsync(int id, CancellationToken cancellationToken = default);
    Task<MembershipAnalyticsViewModel> GetAnalyticsAsync(CancellationToken cancellationToken = default);
}
