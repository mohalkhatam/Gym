using Gym.Repositories.Interfaces;
using Gym.Services.Interfaces;
using Gym.ViewModel.Member;

namespace Gym.Services.Classes
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository memberRepo;

        public MemberService(IMemberRepository memberRepo)
        {
            this.memberRepo = memberRepo;
        }
        public async Task<IEnumerable<MemberViewModel>> GetAllMemberAsync(CancellationToken ct = default)
        {
            var members = await memberRepo.GetAllAsync(ct);
            var memberVM = members.Select(M => new MemberViewModel()
            {
                Id = M.Id,
                Name = M.Name,
                Gender = M.Gender.ToString(),
                Phone = M.Phone,
                Email = M.Email
            });
            return memberVM;
        }

        public async Task<MemberDetailsViewModel> GetMemberDetailsAsync(int id, CancellationToken ct = default)
        {
            var member = await memberRepo.GetAsyncById(id, ct);
            if (member is null) return null;
            var merberVM = new MemberDetailsViewModel()
            {
                Id = member.Id,
                Name = member.Name,
                Email = member.Email,
                Phone = member.Phone,
                Gender = member.Gender.ToString(),
                DateOfBirth = member.DateOfBirth.ToString(),
                Address = $"{member.Address.BuildingNumber} - {member.Address.Street} - {member.Address.Country}"
            };
            return merberVM;
        }
    }
}
