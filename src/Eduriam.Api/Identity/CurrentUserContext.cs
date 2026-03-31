using System.Security.Claims;
using Eduriam.Data.Identity;
using Eduriam.Application.Exceptions;
using Eduriam.Application.Errors;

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
            : throw new UnauthorizedException(ErrorCodes.UserNotAuthenticated);
    }
}
