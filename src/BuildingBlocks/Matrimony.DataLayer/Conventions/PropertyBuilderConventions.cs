using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.DataLayer.Conventions;

public static class PropertyBuilderConventions
{
    public static PropertyBuilder<TProperty> StoreAsString<TProperty>(this PropertyBuilder<TProperty> builder, int maxLength = 32) =>
        builder.HasConversion<string>().HasMaxLength(maxLength);

    public static PropertyBuilder<TProperty> StoreAsRequiredString<TProperty>(this PropertyBuilder<TProperty> builder, int maxLength = 32) =>
        builder.StoreAsString(maxLength).IsRequired();

    public static ComplexTypePropertyBuilder<TProperty> StoreAsString<TProperty>(this ComplexTypePropertyBuilder<TProperty> builder, int maxLength = 32) =>
        builder.HasConversion<string>().HasMaxLength(maxLength);
}
