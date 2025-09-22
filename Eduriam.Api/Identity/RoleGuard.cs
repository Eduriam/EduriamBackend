using Eduriam.Data.Entities;
using Eduriam.Data.Identity;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;

namespace Eduriam.Api.Identity;

public class RoleGuard : IRoleGuard
{
    public User User { get; } = default!;
    public IList<string> Roles { get; } = [];
    public RoleGuard(IHttpContextAccessor httpContextAccessor, UserManager<User> userManager)
    {
        if (httpContextAccessor.HttpContext.User.Identity.IsAuthenticated)
        {
            var id = httpContextAccessor.HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);
            User = userManager.FindByIdAsync(id).Result;
            Roles = userManager.GetRolesAsync(User).Result;
        }
    }
}
