using Eduriam.Data.Data;
using Eduriam.Data.Enums;
using Eduriam.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace Eduriam.Application.Services.Implementations;

public class LeagueProgressService(AppDbContext dbContext) : ILeagueProgressService
{
    private const int MaxPlayersPerGroup = 20;

    public async Task TrackSessionCompletedAsync(int userId, int scoreDelta)
    {
        if (scoreDelta <= 0)
            return;

        var nowUtc = DateTime.UtcNow;
        var activeTournament = await dbContext.LeagueTournaments
            .Where(x => x.EndsAtUtc == null && x.StartsAtUtc <= nowUtc)
            .OrderByDescending(x => x.StartsAtUtc)
            .Select(x => new { x.Id })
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

        var leagueTier = await dbContext.Users
            .Where(x => x.Id == userId)
            .Select(x => x.CurrentLeague)
            .FirstOrDefaultAsync();

        if (!leagueTier.HasValue)
            return;

        var group = await ResolveGroupAsync(activeTournament.Id, leagueTier.Value, nowUtc);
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

    private async Task<TournamentGroup> ResolveGroupAsync(int seasonId, LeagueType tier, DateTime nowUtc)
    {
        var existingGroupIds = await dbContext.TournamentGroups
            .Where(x => x.LeagueTournamentId == seasonId && x.Tier == tier)
            .Select(x => new
            {
                x.Id,
                x.GroupIndex,
                MemberCount = x.Users.Count,
                LastJoinedAtUtc = x.Users
                    .OrderByDescending(p => p.JoinedAtUtc)
                    .Select(p => (DateTime?)p.JoinedAtUtc)
                    .FirstOrDefault()
            })
            .ToListAsync();

        var selectedGroup = existingGroupIds
            .Where(x => x.MemberCount < MaxPlayersPerGroup)
            .OrderBy(x => x.LastJoinedAtUtc.HasValue ? Math.Abs((nowUtc - x.LastJoinedAtUtc.Value).Ticks) : long.MaxValue)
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
