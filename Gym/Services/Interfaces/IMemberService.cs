using Gym.ViewModel.Member;

namespace Gym.Services.Interfaces
{
    public interface IMemberService
    {
        Task<IEnumerable<MemberViewModel>> GetAllMemberAsync(CancellationToken ct = default);
        Task<MemberDetailsViewModel?> GetMemberDetailsAsync(int id, CancellationToken ct = default);
        Task<MemberFormViewModel?> GetMemberForEditAsync(int id, CancellationToken ct = default);
        Task<bool> CreateMemberAsync(MemberFormViewModel model, CancellationToken ct = default);
        Task<bool> UpdateMemberAsync(int id, MemberFormViewModel model, CancellationToken ct = default);
        Task<bool> DeleteMemberAsync(int id, CancellationToken ct = default);
        Task<bool> DeletePhotoAsync(int id, CancellationToken ct = default);
        Task<string?> GetPhotoAsync(int id, CancellationToken ct = default);
    }
}
