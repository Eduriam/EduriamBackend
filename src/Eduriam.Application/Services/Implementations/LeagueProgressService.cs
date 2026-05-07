using Eduriam.Data.Data;
using Eduriam.Data.Enums;
using Eduriam.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Eduriam.Application.Options;

namespace Eduriam.Application.Services.Implementations;

public class LeagueProgressService(AppDbContext dbContext, IOptions<LeagueTournamentOptions> leagueTournamentOptions) : ILeagueProgressService
{
    private readonly LeagueTournamentOptions _leagueTournamentOptions = leagueTournamentOptions.Value;

    public async Task TrackSessionCompletedAsync(int userId, int scoreDelta)
    {
        if (scoreDelta <= 0)
            return;

        var user = await dbContext.Users
            .FirstOrDefaultAsync(x => x.Id == userId);

        if (user is null)
            return;

        user.Xp += scoreDelta;

        var nowUtc = DateTime.UtcNow;
        var activeTournament = await dbContext.LeagueTournaments
            .Where(x => x.EndsAtUtc == null && x.StartsAtUtc <= nowUtc)
            .OrderByDescending(x => x.StartsAtUtc)
            .Select(x => new { x.Id, x.StartsAtUtc, x.EndsAtUtc })
            .FirstOrDefaultAsync();

        if (activeTournament is null)
            return;

        var participant = await dbContext.TournamentGroupUsers
            .FirstOrDefaultAsync(x => x.LeagueTournamentId == activeTournament.Id && x.UserId == userId);

        if (participant is not null)
        {
            participant.Score += scoreDelta;
            return;
        }

        if (!user.CurrentLeague.HasValue)
            user.CurrentLeague = LeagueType.Iron;

        var leagueTier = user.CurrentLeague;
        if (!leagueTier.HasValue)
            return;

        var group = await ResolveGroupAsync(activeTournament.Id, leagueTier.Value, nowUtc, activeTournament.StartsAtUtc, activeTournament.EndsAtUtc);
        var participantToAdd = new TournamentGroupUser
        {
            LeagueTournamentId = activeTournament.Id,
            UserId = userId,
            JoinedAtUtc = nowUtc,
            Score = scoreDelta,
        };

        if (group.Id > 0)
            participantToAdd.TournamentGroupId = group.Id;
        else
            participantToAdd.TournamentGroup = group;

        dbContext.TournamentGroupUsers.Add(participantToAdd);
    }

    private async Task<TournamentGroup> ResolveGroupAsync(int seasonId, LeagueType tier, DateTime nowUtc, DateTime tournamentStartsAtUtc, DateTime? tournamentEndsAtUtc)
    {
        var existingGroupIds = await dbContext.TournamentGroups
            .Where(x => x.LeagueTournamentId == seasonId && x.Tier == tier)
            .Select(x => new
            {
                x.Id,
                x.GroupIndex,
                MemberCount = x.Users.Count,
                LastSessionCompletedAtUtc = dbContext.StudySessionStatistics
                    .Where(s => s.FinishedAt >= tournamentStartsAtUtc
                                && s.FinishedAt <= nowUtc
                                && (!tournamentEndsAtUtc.HasValue || s.FinishedAt <= tournamentEndsAtUtc.Value)
                                && x.Users.Select(u => u.UserId).Contains(s.UserId))
                    .OrderByDescending(s => s.FinishedAt)
                    .Select(s => (DateTime?)s.FinishedAt)
                    .FirstOrDefault()
            })
            .ToListAsync();

        var selectedGroup = existingGroupIds
            .Where(x => x.MemberCount < _leagueTournamentOptions.MaxPlayersPerGroup
                        && x.LastSessionCompletedAtUtc.HasValue
                        && Math.Abs((nowUtc - x.LastSessionCompletedAtUtc.Value).Ticks) <= TimeSpan.FromMinutes(_leagueTournamentOptions.SessionCompletionMatchGapMinutes).Ticks)
            // Match users into similarly active groups to keep leaderboard cohorts paced by recent activity.
            .OrderBy(x => Math.Abs((nowUtc - x.LastSessionCompletedAtUtc!.Value).Ticks))
            .ThenBy(x => x.GroupIndex)
            .FirstOrDefault();

        if (selectedGroup is not null)
            return new TournamentGroup { Id = selectedGroup.Id };

        var newGroupIndex = existingGroupIds.Count == 0
            ? 0
            : existingGroupIds.Max(x => x.GroupIndex) + 1;

        var newGroup = new TournamentGroup
        {
            LeagueTournamentId = seasonId,
            Tier = tier,
            GroupIndex = newGroupIndex,
        };

        dbContext.TournamentGroups.Add(newGroup);
        return newGroup;
    }
}
