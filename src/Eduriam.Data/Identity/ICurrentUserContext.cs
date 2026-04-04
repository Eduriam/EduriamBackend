namespace Eduriam.Data.Identity;

public interface ICurrentUserContext
{
    int UserId { get; }
    bool TryGetUserId(out int userId);
}
