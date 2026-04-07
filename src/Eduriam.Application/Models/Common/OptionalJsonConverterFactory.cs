using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Eduriam.Application.Models.Common;

public sealed class OptionalJsonConverterFactory : JsonConverter
{
    public override bool CanConvert(Type objectType)
        => objectType.IsGenericType && objectType.GetGenericTypeDefinition() == typeof(Optional<>);

    public override object? ReadJson(JsonReader reader, Type objectType, object? existingValue, JsonSerializer serializer)
    {
        var innerType = objectType.GetGenericArguments()[0];

        if (reader.TokenType == JsonToken.Null)
        {
            var optionalNull = Activator.CreateInstance(objectType, args: [null]);
            return optionalNull;
        }

        var token = JToken.Load(reader);
        var innerValue = token.ToObject(innerType, serializer);
        return Activator.CreateInstance(objectType, args: [innerValue]);
    }

    public override void WriteJson(JsonWriter writer, object? value, JsonSerializer serializer)
    {
        if (value is null)
        {
            writer.WriteNull();
            return;
        }

        var type = value.GetType();
        var hasValue = (bool)type.GetProperty(nameof(Optional<int>.HasValue))!.GetValue(value)!;
        if (!hasValue)
        {
            writer.WriteNull();
            return;
        }

        var inner = type.GetProperty(nameof(Optional<int>.Value))!.GetValue(value);
        serializer.Serialize(writer, inner);
    }
}

