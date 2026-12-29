namespace Gym.ViewModel.Membership;

public class MembershipAnalyticsViewModel
{
    public int Total { get; set; }
    public int Active { get; set; }
    public int Inactive { get; set; }
    public int Upcoming { get; set; }
    public int Expired { get; set; }
    public int Cancelled { get; set; }
    public double ActivePercentage => Total == 0 ? 0 : Active * 100d / Total;
    public double InactivePercentage => Total == 0 ? 0 : Inactive * 100d / Total;
}