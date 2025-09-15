using Eduriam.Data.Entities;

namespace Eduriam.Data.Identity
{
    public interface IRoleGuard
    {
        public User user { get; }
        public IList<string> roles { get; }
    }
}
