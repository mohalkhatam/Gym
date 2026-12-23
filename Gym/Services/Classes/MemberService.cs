using AutoMapper;
using Gym.Entities;
using Gym.Entities.Enums;
using Gym.Repositories.Interfaces;
using Gym.Services.Interfaces;
using Gym.ViewModel.Member;

namespace Gym.Services.Classes
{
    public class MemberService : IMemberService
    {
        private readonly IGenericRepository<Member> memberRepo;
        private readonly IMapper mapper;

        public MemberService(IGenericRepository<Member> memberRepo, IMapper mapper)
        {
            this.memberRepo = memberRepo;
            this.mapper = mapper;
        }
        public async Task<IEnumerable<MemberViewModel>> GetAllMemberAsync(CancellationToken ct = default)
        {
            var members = await memberRepo.GetAllAsync(ct);
            var memberVM = mapper.Map<IEnumerable<MemberViewModel>>(members);
            return memberVM;
        }

        public async Task<MemberDetailsViewModel?> GetMemberDetailsAsync(int id, CancellationToken ct = default)
        {
            var member = await memberRepo.GetByIdAsync(id, ct);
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

        public async Task<MemberFormViewModel?> GetMemberForEditAsync(int id, CancellationToken ct = default)
        {
            var member = await memberRepo.GetByIdAsync(id, ct);
            if (member is null) return null;

            return new MemberFormViewModel
            {
                Id = member.Id,
                Name = member.Name,
                Email = member.Email,
                Phone = member.Phone,
                DateOfBirth = member.DateOfBirth,
                Gender = member.Gender,
                Street = member.Address.Street,
                Country = member.Address.Country,
                BuildingNumber = member.Address.BuildingNumber
            };
        }

        public async Task<bool> CreateMemberAsync(MemberFormViewModel model, CancellationToken ct = default)
        {
            var member = MapToMember(model);
            await memberRepo.AddAsync(member, ct);
            return await memberRepo.SaveChangesAsync(ct) > 0;
        }

        public async Task<bool> UpdateMemberAsync(int id, MemberFormViewModel model, CancellationToken ct = default)
        {
            var member = await memberRepo.GetByIdAsync(id, ct);
            if (member is null) return false;

            member.Name = model.Name;
            member.Email = model.Email;
            member.Phone = model.Phone;
            member.DateOfBirth = model.DateOfBirth;
            member.Gender = model.Gender;
            member.Address = new Address
            {
                Street = model.Street,
                Country = model.Country,
                BuildingNumber = model.BuildingNumber
            };
            member.UpdatedAt = DateTime.UtcNow;

            return await memberRepo.SaveChangesAsync(ct) > 0;
        }

        public async Task<bool> DeleteMemberAsync(int id, CancellationToken ct = default)
        {
            var member = await memberRepo.GetByIdAsync(id, ct);
            if (member is null) return false;

            memberRepo.Remove(member);
            return await memberRepo.SaveChangesAsync(ct) > 0;
        }

        private static Member MapToMember(MemberFormViewModel model)
        {
            return new Member
            {
                Name = model.Name,
                Email = model.Email,
                Phone = model.Phone,
                DateOfBirth = model.DateOfBirth,
                Gender = model.Gender,
                Address = new Address
                {
                    Street = model.Street,
                    Country = model.Country,
                    BuildingNumber = model.BuildingNumber
                },
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
        }
    }
}
