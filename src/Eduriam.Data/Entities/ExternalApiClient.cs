using Eduriam.Data.Entities.Base;
using Eduriam.Data.Enums;

namespace Eduriam.Data.Entities;

public class ExternalApiClient : EntityBase
{
    public string ClientId { get; set; } = default!;
    public string ClientSecret { get; set; } = default!;
    public string Name { get; set; } = default!;
    public DateTime ExpirationDate { get; set; }
    public ExternalClientType Type { get; set; }
}
