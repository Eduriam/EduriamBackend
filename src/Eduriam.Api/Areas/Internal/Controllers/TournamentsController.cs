using Eduriam.Application.Models.Internal;
using Eduriam.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace Eduriam.Api.Areas.Internal.Controllers;

public sealed class TournamentsController(ITournamentSettlementService tournamentSettlement) : BaseInternalController
{
    [HttpPost("settlement")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Settlement([FromBody] TournamentSettlementRequest request,
        CancellationToken cancellationToken)
    {
        await tournamentSettlement.ApplyAsync(request, cancellationToken);
        return NoContent();
    }
}
