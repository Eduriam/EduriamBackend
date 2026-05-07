using Eduriam.Data.Enums;
using FluentValidation;

namespace Eduriam.Application.Models.Internal;

public sealed class TournamentSettlementRequest
{
    public List<LeagueChangeItem> LeagueChanges { get; set; } = [];
    public List<FirstPlaceItem> FirstPlaces { get; set; } = [];
}

public sealed class LeagueChangeItem
{
    public int UserId { get; set; }
    public int TargetLeague { get; set; }
    public bool Promoted { get; set; }
}

public sealed class FirstPlaceItem
{
    public int UserId { get; set; }
    public int LeagueDuringTournament { get; set; }
}

internal sealed class TournamentSettlementRequestValidator : AbstractValidator<TournamentSettlementRequest>
{
    public TournamentSettlementRequestValidator()
    {
        RuleFor(x => x.LeagueChanges).NotNull();
        RuleFor(x => x.FirstPlaces).NotNull();

        RuleForEach(x => x.LeagueChanges).ChildRules(change =>
        {
            change.RuleFor(c => c.TargetLeague)
                .Must(v => Enum.IsDefined(typeof(LeagueType), v));
        });

        RuleForEach(x => x.FirstPlaces).ChildRules(fp =>
        {
            fp.RuleFor(f => f.LeagueDuringTournament)
                .Must(v => Enum.IsDefined(typeof(LeagueType), v));
        });
    }
}
