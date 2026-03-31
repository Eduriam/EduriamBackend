using Eduriam.Application.Models.Reports;
using Eduriam.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace Eduriam.Api.Controllers;

public class ReportsController(IReportService reportService) : BaseApiController
{
    [HttpPost]
    public async Task<IActionResult> CreateReport(CreateReportModel model)
    {
        await reportService.CreateReportAsync(model);
        return NoContent();
    }
}

