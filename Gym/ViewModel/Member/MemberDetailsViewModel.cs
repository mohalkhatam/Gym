namespace Gym.ViewModel.Member
{
    public class MemberDetailsViewModel : MemberViewModel
    {
        public string DateOfBirth { set; get; }
        public string Address { set; get; }
        public string? PlanName { set;get;}
        public string? MembershipStatus { set; get; }
        public string? MemberShipStartDate { set; get; }
        public string? MemberShipEndDate { set; get; }
        public string? PhotoUrl { get; set; }
    }
}
