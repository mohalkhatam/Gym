using Microsoft.AspNetCore.Identity;

namespace Gym.Auth;

public class ApplicationUser : IdentityUser
{
    public string DisplayName { get; set; } = string.Empty;
}