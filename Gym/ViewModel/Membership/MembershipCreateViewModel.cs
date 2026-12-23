using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Gym.ViewModel.Membership;

public class MembershipCreateViewModel
{
    [Range(1, int.MaxValue, ErrorMessage = "Select a member.")]
    public int MemberId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Select a plan.")]
    public int PlanId { get; set; }

    [DataType(DataType.Date)]
    public DateTime StartDate { get; set; } = DateTime.Today;

    [DataType(DataType.Date)]
    public DateTime EndDate { get; set; } = DateTime.Today.AddDays(30);

    public IReadOnlyList<SelectListItem> Members { get; set; } = [];
    public IReadOnlyList<SelectListItem> Plans { get; set; } = [];
}
