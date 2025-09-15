using System.Text.Json.Serialization;

namespace Eduriam.Data.Entities.Enums
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum LessonType
    {
        VOCABULARY,
        GRAMMAR,
        LISTENING,
        SPEAKING,
        PRONUNCIATION,
        READING
    }
}
