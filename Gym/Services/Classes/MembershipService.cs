using Gym.Entities;
using Gym.Repositories.Interfaces;
using Gym.Services.Interfaces;
using Gym.ViewModel.Membership;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Gym.Services.Classes;

public class MembershipService : IMembershipService
{
    private readonly IGenericRepository<MemberShip> membershipRepository;
    private readonly IGenericRepository<Member> memberRepository;
    private readonly IGenericRepository<Plan> planRepository;

    public MembershipService(
        IGenericRepository<MemberShip> membershipRepository,
        IGenericRepository<Member> memberRepository,
        IGenericRepository<Plan> planRepository)
    {
        this.membershipRepository = membershipRepository;
        this.memberRepository = memberRepository;
        this.planRepository = planRepository;
    }

    public async Task<IReadOnlyList<MembershipIndexViewModel>> GetAllMembershipsAsync(
        CancellationToken cancellationToken = default)
    {
        var memberships = await membershipRepository.GetAllAsync(
            cancellationToken,
            membership => membership.Member,
            membership => membership.Plan);

        return memberships
            .OrderByDescending(membership => membership.StartDate)
            .Select(membership => new MembershipIndexViewModel
            {
                Id = membership.Id,
                MemberId = membership.MemberId,
                MemberName = membership.Member.Name,
                MemberEmail = membership.Member.Email,
                MemberPhone = membership.Member.Phone,
                PlanId = membership.PlanId,
                PlanName = membership.Plan.Name,
                PlanPrice = membership.Plan.Price,
                StartDate = membership.StartDate,
                EndDate = membership.EndDate,
                Status = membership.status
            })
            .ToList();
    }

    public async Task<bool> CancelMembershipAsync(int id, CancellationToken cancellationToken = default)
    {
        var membership = await membershipRepository.GetByIdAsync(id, cancellationToken);
        if (membership is null || membership.IsCancelled || membership.EndDate <= DateTime.UtcNow)
            return false;

        membership.IsCancelled = true;
        membership.UpdatedAt = DateTime.UtcNow;
        return await membershipRepository.SaveChangesAsync(cancellationToken) > 0;
    }

    public async Task<MembershipAnalyticsViewModel> GetAnalyticsAsync(CancellationToken cancellationToken = default)
    {
        var memberships = await membershipRepository.GetAllAsync(cancellationToken);
        var now = DateTime.UtcNow;
        var active = memberships.Count(x => !x.IsCancelled && x.StartDate <= now && x.EndDate > now);
        var upcoming = memberships.Count(x => !x.IsCancelled && x.StartDate > now);
        var expired = memberships.Count(x => !x.IsCancelled && x.EndDate <= now);
        var cancelled = memberships.Count(x => x.IsCancelled);
        return new MembershipAnalyticsViewModel
        {
            Total = memberships.Count,
            Active = active,
            Upcoming = upcoming,
            Expired = expired,
            Cancelled = cancelled,
            Inactive = memberships.Count - active
        };
    }

    public async Task<MembershipCreateViewModel> GetCreateModelAsync(
        int? memberId = null,
        CancellationToken cancellationToken = default)
    {
        var model = new MembershipCreateViewModel
        {
            MemberId = memberId.GetValueOrDefault()
        };

        await PopulateCreateOptionsAsync(model, cancellationToken);
        return model;
    }

    public async Task PopulateCreateOptionsAsync(
        MembershipCreateViewModel model,
        CancellationToken cancellationToken = default)
    {
        var members = await memberRepository.GetAllAsync(cancellationToken);
        var plans = await planRepository.GetAllAsync(cancellationToken);

        model.Members = members
            .OrderBy(member => member.Name)
            .Select(member => new SelectListItem
            {
                Text = $"{member.Name} ({member.Email})",
                Value = member.Id.ToString(),
                Selected = member.Id == model.MemberId
            })
            .ToList();

        model.Plans = plans
            .Where(plan => plan.IsActive)
            .OrderBy(plan => plan.Name)
            .Select(plan => new SelectListItem
            {
                Text = $"{plan.Name} - {plan.Price:C}",
                Value = plan.Id.ToString(),
                Selected = plan.Id == model.PlanId
            })
            .ToList();
    }

    public async Task<string?> CreateMembershipAsync(
        MembershipCreateViewModel model,
        CancellationToken cancellationToken = default)
    {
        var member = await memberRepository.GetByIdAsync(model.MemberId, cancellationToken);
        if (member is null)
        {
            return "The selected member does not exist.";
        }

        var plan = await planRepository.GetByIdAsync(model.PlanId, cancellationToken);
        if (plan is null || !plan.IsActive)
        {
            return "The selected plan does not exist or is inactive.";
        }

        if (model.EndDate <= model.StartDate)
        {
            return "The membership end date must be after the start date.";
        }

        var durationDays = (model.EndDate - model.StartDate).TotalDays;
        if (durationDays < 1 || durationDays > 365)
        {
            return "Membership duration must be between 1 and 365 days.";
        }

        var hasOverlappingMembership = await membershipRepository.AnyAsync(
            membership => membership.MemberId == model.MemberId
                && membership.StartDate < model.EndDate
                && model.StartDate < membership.EndDate,
            cancellationToken);

        if (hasOverlappingMembership)
        {
            return "This member already has a membership during the selected dates.";
        }

        var membership = new MemberShip
        {
            MemberId = model.MemberId,
            PlanId = model.PlanId,
            StartDate = model.StartDate,
            EndDate = model.EndDate,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        await membershipRepository.AddAsync(membership, cancellationToken);
        return await membershipRepository.SaveChangesAsync(cancellationToken) > 0
            ? null
            : "The membership could not be created.";
    }
}
