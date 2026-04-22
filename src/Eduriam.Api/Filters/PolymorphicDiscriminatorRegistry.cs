using System.Text.Json.Serialization;
using Eduriam.Application.Models.Courses.Catalog;
using Eduriam.Application.Models.Notices;

namespace Eduriam.Api.Filters;

public static class PolymorphicDiscriminatorRegistry
{
    public const string DiscriminatorPropertyName = "type";

    private static readonly IReadOnlyDictionary<Type, IReadOnlyList<Type>> SubTypesByBaseType;
    private static readonly IReadOnlyDictionary<Type, int> DiscriminatorValueByDerivedType;

    static PolymorphicDiscriminatorRegistry()
    {
        var subTypesByBase = new Dictionary<Type, IReadOnlyList<Type>>();
        var discriminatorValueByDerived = new Dictionary<Type, int>();

        RegisterBaseType(typeof(ProductBaseModel), subTypesByBase, discriminatorValueByDerived);
        RegisterBaseType(typeof(NoticeModel), subTypesByBase, discriminatorValueByDerived);

        SubTypesByBaseType = subTypesByBase;
        DiscriminatorValueByDerivedType = discriminatorValueByDerived;
    }

    public static IReadOnlyList<Type> GetSubTypes(Type baseType)
        => SubTypesByBaseType.TryGetValue(baseType, out var subTypes)
            ? subTypes
            : [];

    public static bool HasDiscriminator(Type baseType)
        => SubTypesByBaseType.ContainsKey(baseType);

    public static bool TryGetDiscriminatorValue(Type derivedType, out int discriminatorValue)
        => DiscriminatorValueByDerivedType.TryGetValue(derivedType, out discriminatorValue);

    private static void RegisterBaseType(Type baseType,
        IDictionary<Type, IReadOnlyList<Type>> subTypesByBase,
        IDictionary<Type, int> discriminatorValueByDerived)
    {
        var derivedTypeAttributes = baseType
            .GetCustomAttributes(typeof(JsonDerivedTypeAttribute), inherit: false)
            .Cast<JsonDerivedTypeAttribute>()
            .ToArray();

        if (derivedTypeAttributes.Length == 0)
            return;

        var subTypes = new List<Type>(derivedTypeAttributes.Length);
        foreach (var derivedTypeAttribute in derivedTypeAttributes)
        {
            var derivedType = derivedTypeAttribute.DerivedType;
            if (derivedType is null)
                continue;

            if (derivedTypeAttribute.TypeDiscriminator is not int discriminatorValue)
                continue;

            subTypes.Add(derivedType);
            discriminatorValueByDerived[derivedType] = discriminatorValue;
        }

        if (subTypes.Count > 0)
            subTypesByBase[baseType] = subTypes;
    }
}
