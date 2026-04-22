namespace Eduriam.Application.Services;

public interface IUsernameGeneratorService
{
    Task<string> GenerateUniqueUsernameAsync(string displayNameSource, CancellationToken cancellationToken = default);
}
