using Eduriam.Data.Entities;

namespace Eduriam.Data.Repositories;

public interface ICmsClientRepository : IRepositoryBase<CmsClient>
{
    Task<CmsClient?> GetByClientIdAsync(string clientId);
}
