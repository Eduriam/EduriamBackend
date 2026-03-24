using Eduriam.Data.Entities.Base;

namespace Eduriam.Data.Entities;

public class CmsClient : EntityBase
{
    public string ClientId { get; set; } = default!;
    public string ClientSecret { get; set; } = default!;
    public string Name { get; set; } = default!;
    public DateTime ExpirationDate { get; set; }
}
