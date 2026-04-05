using System.Collections.Generic;
using System.Globalization;
using System.Text.Json.Nodes;
using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace Eduriam.Api.Filters;

/// <summary>
/// Adds <c>x-enum-varnames</c> parallel to integer <c>enum</c> values so OpenAPI clients (e.g. openapi-typescript) can emit symbolic names.
/// Order matches <see cref="OpenApiSchema.Enum"/> as produced by Swashbuckle.
/// </summary>
public sealed class EnumVarNamesSchemaFilter : ISchemaFilter
{
    public void Apply(IOpenApiSchema schema, SchemaFilterContext context)
    {
        var type = Nullable.GetUnderlyingType(context.Type) ?? context.Type;
        if (!type.IsEnum || schema is not OpenApiSchema concreteSchema)
            return;

        if (concreteSchema.Enum is not { Count: > 0 } enumNodes)
            return;

        var underlying = Enum.GetUnderlyingType(type);
        var varnames = new JsonArray();

        foreach (var node in enumNodes)
        {
            if (!TryGetIntegralValue(node, out var integral))
            {
                varnames.Add(JsonValue.Create($"UNKNOWN_{varnames.Count}")!);
                continue;
            }

            object converted;
            try
            {
                converted = Convert.ChangeType(integral, underlying, CultureInfo.InvariantCulture)!;
            }
            catch (InvalidCastException)
            {
                varnames.Add(JsonValue.Create($"UNKNOWN_{varnames.Count}")!);
                continue;
            }
            catch (OverflowException)
            {
                varnames.Add(JsonValue.Create($"UNKNOWN_{varnames.Count}")!);
                continue;
            }

            var name = Enum.GetName(type, converted);
            var label = name ?? integral.ToString(CultureInfo.InvariantCulture);
            varnames.Add(JsonValue.Create(label)!);
        }

        concreteSchema.Extensions ??= new Dictionary<string, IOpenApiExtension>();
        concreteSchema.Extensions["x-enum-varnames"] = new JsonNodeExtension(varnames);
    }

    private static bool TryGetIntegralValue(JsonNode? node, out long value)
    {
        value = 0;
        if (node is not JsonValue jsonValue)
            return false;

        if (jsonValue.TryGetValue(out int i32))
        {
            value = i32;
            return true;
        }

        if (jsonValue.TryGetValue(out long i64))
        {
            value = i64;
            return true;
        }

        if (jsonValue.TryGetValue(out double d) && d >= long.MinValue && d <= long.MaxValue)
        {
            value = (long)d;
            return true;
        }

        if (jsonValue.TryGetValue(out decimal dec))
        {
            try
            {
                value = (long)dec;
                return true;
            }
            catch (OverflowException)
            {
                return false;
            }
        }

        return false;
    }
}
