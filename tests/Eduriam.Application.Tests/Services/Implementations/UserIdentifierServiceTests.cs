using Eduriam.Application.Services.Implementations;
using FluentAssertions;

namespace Eduriam.Application.Tests.Services.Implementations;

public sealed class UserIdentifierServiceTests
{
    [Fact]
    public void GenerateRandomIdentifier_ReturnsLength10_AndOnlyAllowedCharacters()
    {
        // Arrange
        const int samples = 25;

        // Act
        var ids = Enumerable.Range(0, samples)
            .Select(_ => UserIdentifierService.GenerateRandomIdentifier())
            .ToList();

        // Assert
        ids.Should().OnlyContain(id => id.Length == 10);
        ids.Should().OnlyContain(id => System.Text.RegularExpressions.Regex.IsMatch(id, "^[A-Za-z0-9]{10}$"));
    }
}

