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
        private readonly IWebHostEnvironment environment;

        public MemberService(IGenericRepository<Member> memberRepo, IMapper mapper)
        {
            this.memberRepo = memberRepo;
            this.mapper = mapper;
            this.environment = environment;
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
                , PhotoUrl = member.Photo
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
            member.Photo = await SavePhotoAsync(model.Photo, ct);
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
            if (model.Photo is not null)
            {
                DeleteStoredPhoto(member.Photo);
                member.Photo = await SavePhotoAsync(model.Photo, ct);
            }

            return await memberRepo.SaveChangesAsync(ct) > 0;
        }

        public async Task<string?> GetPhotoAsync(int id, CancellationToken ct = default)
            => (await memberRepo.GetByIdAsync(id, ct))?.Photo;

        public async Task<bool> DeletePhotoAsync(int id, CancellationToken ct = default)
        {
            var member = await memberRepo.GetByIdAsync(id, ct);
            if (member is null || string.IsNullOrWhiteSpace(member.Photo)) return false;
            DeleteStoredPhoto(member.Photo);
            member.Photo = null;
            member.UpdatedAt = DateTime.UtcNow;
            return await memberRepo.SaveChangesAsync(ct) > 0;
        }

        private async Task<string?> SavePhotoAsync(IFormFile? photo, CancellationToken ct)
        {
            if (photo is null || photo.Length == 0) return null;
            var allowed = new[] { ".jpg", ".jpeg", ".png", ".webp" };
            var extension = Path.GetExtension(photo.FileName).ToLowerInvariant();
            if (!allowed.Contains(extension) || photo.Length > 5 * 1024 * 1024) return null;
            var directory = Path.Combine(environment.WebRootPath, "uploads", "members");
            Directory.CreateDirectory(directory);
            var fileName = $"{Guid.NewGuid():N}{extension}";
            await using var stream = File.Create(Path.Combine(directory, fileName));
            await photo.CopyToAsync(stream, ct);
            return $"/uploads/members/{fileName}";
        }

        private void DeleteStoredPhoto(string? photo)
        {
            if (string.IsNullOrWhiteSpace(photo)) return;
            var path = Path.Combine(environment.WebRootPath, photo.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
            if (File.Exists(path)) File.Delete(path);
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
