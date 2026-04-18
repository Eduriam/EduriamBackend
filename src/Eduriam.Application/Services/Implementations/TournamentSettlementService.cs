using Eduriam.Application.Models.Internal;
using Eduriam.Application.Services;
using Eduriam.Data.Data;
using Eduriam.Data.Enums;
using Microsoft.EntityFrameworkCore;

namespace Eduriam.Application.Services.Implementations;

public sealed class TournamentSettlementService(
    AppDbContext dbContext,
    IAchievementProgressService achievementProgress,
    INoticeService noticeService) : ITournamentSettlementService
{
    public async Task ApplyAsync(TournamentSettlementRequest request, CancellationToken cancellationToken = default)
    {
        var achievementPairs = new List<(int UserId, AchievementLevelUpNotification Notification)>();

        foreach (var change in request.LeagueChanges)
        {
            foreach (var n in await achievementProgress.SyncLeagueTierAsync(change.UserId))
                achievementPairs.Add((change.UserId, n));
        }

        foreach (var fp in request.FirstPlaces)
        {
            foreach (var n in await achievementProgress.OnLeagueFirstPlaceAnyAsync(fp.UserId))
                achievementPairs.Add((fp.UserId, n));

            if ((LeagueType)fp.LeagueDuringTournament == LeagueType.Mythic)
            {
                foreach (var n in await achievementProgress.OnLeagueFirstPlaceMythicAsync(fp.UserId))
                    achievementPairs.Add((fp.UserId, n));
            }
        }

        await dbContext.SaveChangesAsync(cancellationToken);

        foreach (var (userId, n) in achievementPairs)
        {
            await noticeService.TryAddAchievementEarnedNoticeAsync(
                userId, n.AchievementId, n.Name, n.Description, string.Empty);
        }

        foreach (var change in request.LeagueChanges)
        {
            var league = (LeagueType)change.TargetLeague;
            if (change.Promoted)
                await noticeService.TryAddLeaguePromotedNoticeAsync(change.UserId, league);
            else
                await noticeService.TryAddLeagueDemotedNoticeAsync(change.UserId, league);
        }
    }
}
