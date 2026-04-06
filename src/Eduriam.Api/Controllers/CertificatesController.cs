using Eduriam.Application.Models.Certificates;
using Eduriam.Application.Services;
using Eduriam.Data.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Eduriam.Api.Controllers;

public class CertificatesController(ICertificateService certificateService) : BaseApiController
{
    [HttpGet("{id:int}")]
    [Authorize(Roles = nameof(UserRole.PremiumUser))]
    public async Task<ActionResult<CertificateModel>> GetCertificate(int id)
    {
        var model = await certificateService.GetCertificateAsync(id);
        return Single(model);
    }
}

