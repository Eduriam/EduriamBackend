using Eduriam.Data.Enums;

namespace Eduriam.Application.Services;

public interface IFeedNoticePublisher
{
    Task TryPublishFeedItemFromNoticeAsync<T>(int actorUserId, NoticeType noticeType, T payload, DateTime publishedAt) where T : class;
}
