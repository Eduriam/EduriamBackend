using System.Net;
using Eduriam.Api.Middlewares;
using Eduriam.Application.Errors;
using Eduriam.Application.Exceptions;
using FluentAssertions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using NSubstitute;

namespace Eduriam.Api.IntegrationTests.Middlewares;

public sealed class GlobalExceptionHandlerTests
{
    [Theory]
    [InlineData(typeof(NotFoundException), (int)HttpStatusCode.NotFound, "Not Found", "https://httpstatuses.com/404")]
    [InlineData(typeof(HandledException), (int)HttpStatusCode.BadRequest, "Bad Request", "https://httpstatuses.com/400")]
    [InlineData(typeof(UnauthorizedException), (int)HttpStatusCode.Unauthorized, "Unauthorized", "https://httpstatuses.com/401")]
    [InlineData(typeof(ForbiddenException), (int)HttpStatusCode.Forbidden, "Forbidden", "https://httpstatuses.com/403")]
    [InlineData(typeof(InternalServerErrorException), (int)HttpStatusCode.InternalServerError, "Internal Server Error", "https://httpstatuses.com/500")]
    public async Task TryHandleAsync_WhenKnownAppException_MapsStatusTitleType_AndUsesExceptionCode_AndSafeDetailInProduction(
        Type exceptionType,
        int expectedStatus,
        string expectedTitle,
        string expectedType)
    {
        // Arrange
        const string code = "some_code";
        var ex = (Exception)Activator.CreateInstance(exceptionType, code)!;

        // Act
        var pd = await HandleAsync(Environments.Production, ex);

        // Assert
        pd.Status.Should().Be(expectedStatus);
        pd.Title.Should().Be(expectedTitle);
        pd.Type.Should().Be(expectedType);
        pd.Code.Should().Be(code);
        pd.Detail.Should().Be(code);
        pd.Instance.Should().Be("GET /api/test");
    }

    [Fact]
    public async Task TryHandleAsync_WhenUnknownException_InProduction_UsesGenericDetail_AndInternalServerErrorCode()
    {
        // Arrange
        var ex = new Exception("boom");

        // Act
        var pd = await HandleAsync(Environments.Production, ex);

        // Assert
        pd.Status.Should().Be((int)HttpStatusCode.InternalServerError);
        pd.Title.Should().Be("Internal Server Error");
        pd.Type.Should().Be("https://httpstatuses.com/500");
        pd.Code.Should().Be(ErrorCodes.Common.InternalServerError);
        pd.Detail.Should().Be("An unexpected error occurred. Please try again later.");
        pd.Instance.Should().Be("GET /api/test");
    }

    [Fact]
    public async Task TryHandleAsync_InNonProduction_UsesExceptionMessageAsDetail_EvenForUnknownException()
    {
        // Arrange
        var ex = new Exception("boom");

        // Act
        var pd = await HandleAsync(Environments.Development, ex);

        // Assert
        pd.Status.Should().Be((int)HttpStatusCode.InternalServerError);
        pd.Code.Should().Be(ErrorCodes.Common.InternalServerError);
        pd.Detail.Should().Be("boom");
    }

    private static async Task<ApplicationProblemDetails> HandleAsync(string environmentName, Exception exception)
    {
        var capturedContext = (ProblemDetailsContext?)null;
        var problemDetailsService = Substitute.For<IProblemDetailsService>();
        problemDetailsService
            .TryWriteAsync(Arg.Do<ProblemDetailsContext>(ctx => capturedContext = ctx))
            .Returns(new ValueTask<bool>(true));

        var logger = NullLogger<GlobalExceptionHandler>.Instance;

        var env = Substitute.For<IHostEnvironment>();
        env.EnvironmentName.Returns(environmentName);

        var sut = new GlobalExceptionHandler(problemDetailsService, logger, env);

        var httpContext = new DefaultHttpContext();
        httpContext.Request.Method = "GET";
        httpContext.Request.Path = "/api/test";

        var handled = await sut.TryHandleAsync(httpContext, exception, CancellationToken.None);
        handled.Should().BeTrue();

        capturedContext.Should().NotBeNull();
        capturedContext!.ProblemDetails.Should().BeOfType<ApplicationProblemDetails>();
        return (ApplicationProblemDetails)capturedContext.ProblemDetails;
    }
}

