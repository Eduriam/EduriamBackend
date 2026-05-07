using Eduriam.Application.Models.Feed;
using Eduriam.Data.Enums;
using Eduriam.Data.Filters;
using Eduriam.Data.Results;

namespace Eduriam.Application.Services;

public interface IFeedService
{
    Task<PagedResult<FeedItemResponseModel>> GetMyFeedAsync(PaginationFilter filter);
    Task SetReactionAsync(int feedItemId, FeedReactionType reactionType);
    Task ClearReactionAsync(int feedItemId, FeedReactionType reactionType);
    Task MarkSeenAsync(IReadOnlyList<int> feedItemIds);
}
