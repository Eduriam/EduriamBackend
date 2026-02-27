using Eduriam.Data.Data;
using Eduriam.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace Eduriam.Data.Repositories.Implementations;

public class CmsClientRepository(AppDbContext dataContext) : RepositoryBase<CmsClient>(dataContext), ICmsClientRepository
{
    public async Task<CmsClient?> GetByClientIdAsync(string clientId)
        => await _dbContext.CmsClients.FirstOrDefaultAsync(c => c.ClientId == clientId);
}
