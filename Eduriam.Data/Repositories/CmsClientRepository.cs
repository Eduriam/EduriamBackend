using Eduriam.Data.Data;
using Eduriam.Data.Entities;
using Eduriam.Data.Repositories.Contracts;
using Microsoft.EntityFrameworkCore;

namespace Eduriam.Data.Repositories;

public class CmsClientRepository(AppDbContext dataContext) : RepositoryBase<CmsClient>(dataContext), ICmsClientRepository
{
    public async Task<CmsClient?> GetByClientIdAsync(string clientId)
        => await _dbContext.CmsClients.FirstOrDefaultAsync(c => c.ClientId == clientId);
}
