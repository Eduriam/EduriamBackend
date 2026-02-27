using System.Security.Claims;
using Eduriam.Data.Identity;

namespace Eduriam.Api.Identity;

public class CurrentUserContext(IHttpContextAccessor httpContextAccessor) : ICurrentUserContext
{
    private int? _userId;

    public int UserId => _userId ??= ParseUserId();

    private int ParseUserId()
    {
        var claim = httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(claim, out var id)
            ? id
            : throw new UnauthorizedAccessException("User is not authenticated.");
    }
}
