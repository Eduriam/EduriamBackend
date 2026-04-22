using System.Text.Json;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Eduriam.Application.Models.Common;

/// <summary>
/// Newtonsoft.Json would otherwise serialize <see cref="JsonDocument"/> as an object with
/// <c>rootElement</c> / <c>valueKind</c> instead of the underlying JSON payload.
/// </summary>
public sealed class JsonDocumentNewtonsoftJsonConverter : JsonConverter<JsonDocument>
{
    public override void WriteJson(JsonWriter writer, JsonDocument? value, Newtonsoft.Json.JsonSerializer serializer)
    {
        if (value is null)
        {
            writer.WriteNull();
            return;
        }

        writer.WriteRawValue(value.RootElement.GetRawText());
    }

    public override JsonDocument ReadJson(JsonReader reader, Type objectType, JsonDocument? existingValue, bool hasExistingValue,
        Newtonsoft.Json.JsonSerializer serializer)
    {
        if (reader.TokenType == JsonToken.Null)
            return null!;

        var token = JToken.Load(reader);
        var json = token.ToString(Formatting.None);
        return JsonDocument.Parse(json);
    }
}
