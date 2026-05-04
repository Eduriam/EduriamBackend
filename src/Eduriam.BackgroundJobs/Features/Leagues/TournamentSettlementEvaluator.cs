namespace Eduriam.BackgroundJobs.Features.Leagues;

internal sealed class TournamentSettlementEvaluation
{
    public required int[] ParticipantIds { get; init; }
    public required int[] ResultRanks { get; init; }
    public required int[] LeagueUserIds { get; init; }
    public required int[] TargetLeagues { get; init; }
    public required List<LeagueChangeItemDto> LeagueChanges { get; init; }
    public FirstPlaceItemDto? FirstPlace { get; init; }
}

internal sealed record TournamentParticipantSnapshot(int ParticipantId, int UserId, LeagueType? CurrentLeague);

internal static class TournamentSettlementEvaluator
{
    public static TournamentSettlementEvaluation Evaluate(IReadOnlyList<TournamentParticipantSnapshot> participants, TournamentSlotSettings slotSettings)
    {
        var participantIds = new int[participants.Count];
        var resultRanks = new int[participants.Count];
        var leagueUserIds = new List<int>();
        var targetLeagues = new List<int>();
        var leagueChanges = new List<LeagueChangeItemDto>();

        for (var i = 0; i < participants.Count; i++)
        {
            var participant = participants[i];
            participantIds[i] = participant.ParticipantId;
            resultRanks[i] = i + 1;

            if (!participant.CurrentLeague.HasValue)
                continue;

            var targetLeague = participant.CurrentLeague.Value;
            var promotionSlots = slotSettings.GetPromotionSlots(targetLeague);
            var demotionSlots = slotSettings.GetDemotionSlots(targetLeague);
            var shouldPromote = i < promotionSlots;
            var shouldDemote = i >= participants.Count - demotionSlots && !shouldPromote;
            if (shouldPromote && targetLeague < LeagueType.Mythic)
                targetLeague += 1;
            else if (shouldDemote && targetLeague > LeagueType.Iron)
                targetLeague -= 1;
            else
                continue;

            leagueUserIds.Add(participant.UserId);
            targetLeagues.Add((int)targetLeague);
            leagueChanges.Add(new LeagueChangeItemDto { UserId = participant.UserId, TargetLeague = (int)targetLeague, Promoted = shouldPromote });
        }

        var first = participants.Count > 0 && participants[0].CurrentLeague.HasValue
            ? new FirstPlaceItemDto
            {
                UserId = participants[0].UserId,
                LeagueDuringTournament = (int)participants[0].CurrentLeague!.Value
            }
            : null;

        return new TournamentSettlementEvaluation
        {
            ParticipantIds = participantIds,
            ResultRanks = resultRanks,
            LeagueUserIds = leagueUserIds.ToArray(),
            TargetLeagues = targetLeagues.ToArray(),
            LeagueChanges = leagueChanges,
            FirstPlace = first
        };
    }

    public static TournamentSettlementPayload? CreatePayload(List<LeagueChangeItemDto> leagueChanges, List<FirstPlaceItemDto> firstPlaces)
        => leagueChanges.Count == 0 && firstPlaces.Count == 0
            ? null
            : new TournamentSettlementPayload { LeagueChanges = leagueChanges, FirstPlaces = firstPlaces };
}
