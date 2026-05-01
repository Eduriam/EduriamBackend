using Eduriam.Application.Leagues;
using Eduriam.Application.Mappers;
using Eduriam.Application.Models.Leaderboards;
using Eduriam.Application.Options;
using Eduriam.Data.Data;
using Eduriam.Data.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace Eduriam.Application.Services.Implementations;

public class LeagueLeaderboardService(AppDbContext dbContext, ICurrentUserContext currentUserContext, UserMapper userMapper,
    IOptions<LeagueTournamentOptions> leagueTournamentOptions) : ILeagueLeaderboardService
{
    private readonly LeagueTournamentOptions _leagueTournamentOptions = leagueTournamentOptions.Value;

    public async Task<UserLeaderboardModel?> GetMyLeaderboardAsync()
    {
        var userId = currentUserContext.UserId;
        var nowUtc = DateTime.UtcNow;

        var activeTournament = await dbContext.LeagueTournaments
            .AsNoTracking()
            .Where(x => x.EndsAtUtc == null && x.StartsAtUtc <= nowUtc)
            .OrderByDescending(x => x.StartsAtUtc)
            .FirstOrDefaultAsync();

        if (activeTournament is null)
            return null;

        var myPlacement = await dbContext.TournamentGroupUsers
            .AsNoTracking()
            .Where(x => x.LeagueTournamentId == activeTournament.Id && x.UserId == userId)
            .Select(x => new { x.TournamentGroupId, x.TournamentGroup.Tier })
            .FirstOrDefaultAsync();

        if (myPlacement is null)
            return null;

        var peers = await dbContext.TournamentGroupUsers
            .AsNoTracking()
            .Where(x => x.TournamentGroupId == myPlacement.TournamentGroupId
                && x.LeagueTournamentId == activeTournament.Id)
            .Include(x => x.User)
            .ThenInclude(u => u.Avatar)
            .OrderByDescending(x => x.Score)
            .ThenBy(x => x.JoinedAtUtc)
            .ThenBy(x => x.UserId)
            .ToListAsync();

        var entries = new List<LeaderboardEntryModel>(peers.Count);
        for (var i = 0; i < peers.Count; i++)
            entries.Add(userMapper.ToLeaderboardEntryModel(peers[i], i + 1));

        return new UserLeaderboardModel
        {
            CurrentLeague = myPlacement.Tier,
            TimeLeft = LeagueLeaderboardTimeLeft.Format(nowUtc, activeTournament.StartsAtUtc, _leagueTournamentOptions.ActiveWeekDurationHours),
            Zones = LeagueLeaderboardZones.Compute(peers.Count, myPlacement.Tier, _leagueTournamentOptions),
            Users = entries,
        };
    }
}
