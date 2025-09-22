using Eduriam.Data.Entities;

namespace Eduriam.Data.Identity;

public interface IRoleGuard
{
    User User { get; }
    IList<string> Roles { get; }
}
