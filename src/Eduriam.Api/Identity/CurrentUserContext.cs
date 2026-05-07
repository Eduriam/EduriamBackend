using System.Security.Claims;
using Eduriam.Data.Identity;
using Eduriam.Application.Exceptions;
using Eduriam.Application.Errors;

namespace Eduriam.Api.Identity;

public class CurrentUserContext(IHttpContextAccessor httpContextAccessor) : ICurrentUserContext
{
    private int? _userId;
    private bool _parsedClaimAttempted;
    private bool _parsedClaimOk;
    private int _parsedUserId;

    public int UserId => _userId ??= ParseUserIdRequired();

    public bool TryGetUserId(out int userId)
    {
        EnsureClaimParsed();
        userId = _parsedUserId;
        return _parsedClaimOk;
    }

    private void EnsureClaimParsed()
    {
        if (_parsedClaimAttempted)
            return;

        _parsedClaimAttempted = true;
        var claim = httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier);
        _parsedClaimOk = int.TryParse(claim, out _parsedUserId);
    }

    private int ParseUserIdRequired()
    {
        EnsureClaimParsed();
        return _parsedClaimOk
            ? _parsedUserId
            : throw new UnauthorizedException(ErrorCodes.Auth.UserNotAuthenticated);
    }
}
