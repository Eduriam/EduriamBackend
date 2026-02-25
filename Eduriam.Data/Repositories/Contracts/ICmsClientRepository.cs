using Eduriam.Data.Entities;

namespace Eduriam.Data.Repositories.Contracts;

public interface ICmsClientRepository : IRepositoryBase<CmsClient>
{
    Task<CmsClient?> GetByClientIdAsync(string clientId);
}
