using Microsoft.AspNetCore.Mvc;

namespace Eduriam.Api.Middlewares;

public sealed class ApplicationProblemDetails : ProblemDetails
{
    public required string Code { get; init; }
}

