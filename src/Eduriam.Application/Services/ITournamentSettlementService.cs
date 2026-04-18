using Eduriam.Application.Models.Internal;

namespace Eduriam.Application.Services;

public interface ITournamentSettlementService
{
    Task ApplyAsync(TournamentSettlementRequest request, CancellationToken cancellationToken = default);
}
