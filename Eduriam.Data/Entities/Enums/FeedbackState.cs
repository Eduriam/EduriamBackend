using System.Text.Json.Serialization;

namespace Eduriam.Data.Entities.Enums
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum FeedbackState
    {
        UNDEFINED,
        LIKE,
        DISLIKE   
    }
}
