using System.Text.Json.Nodes;
using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace Eduriam.Api.Filters;

public sealed class PolymorphicDiscriminatorSchemaFilter : ISchemaFilter
{
    public void Apply(IOpenApiSchema schema, SchemaFilterContext context)
    {
        if (schema is not OpenApiSchema concreteSchema)
            return;

        if (!PolymorphicDiscriminatorRegistry.TryGetDiscriminatorValue(context.Type, out var discriminatorValue))
            return;

        concreteSchema.Properties ??= new Dictionary<string, IOpenApiSchema>();
        concreteSchema.Properties[PolymorphicDiscriminatorRegistry.DiscriminatorPropertyName] = new OpenApiSchema
        {
            Type = JsonSchemaType.Integer,
            Format = "int32",
            Enum = [JsonValue.Create(discriminatorValue)!]
        };

        concreteSchema.Required ??= new HashSet<string>(StringComparer.Ordinal);
        concreteSchema.Required.Add(PolymorphicDiscriminatorRegistry.DiscriminatorPropertyName);
    }
}
