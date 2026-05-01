using Eduriam.Application.Models.Users.Patch;
using FluentAssertions;
using Newtonsoft.Json;

namespace Eduriam.Application.Tests.Models.Users.Patch;

public sealed class NotificationPreferencesPatchModelTests
{
    [Fact]
    public void Deserialize_WhenSystemManagedFieldProvided_IgnoresUnknownField()
    {
        // Arrange
        const string payload =
            """
            {
              "smartStudyReminderEnabled": true,
              "smartStudyReminderSystemEnabled": false
            }
            """;

        // Act
        var model = JsonConvert.DeserializeObject<NotificationPreferencesPatchModel>(payload);

        // Assert
        model.Should().NotBeNull();
        model!.SmartStudyReminderEnabled.HasValue.Should().BeTrue();
        model.SmartStudyReminderEnabled.Value.Should().BeTrue();
    }
}
