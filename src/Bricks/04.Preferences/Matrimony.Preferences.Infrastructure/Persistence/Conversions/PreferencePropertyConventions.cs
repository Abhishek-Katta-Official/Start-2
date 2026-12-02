using Matrimony.Preferences.Domain.Values;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Preferences.Infrastructure.Persistence.Conversions;

public static class PreferencePropertyConventions
{
    public static PropertyBuilder<List<PreferenceCriterion>> StoreAsCriteriaJson(this PropertyBuilder<List<PreferenceCriterion>> builder) =>
        builder.HasConversion(new PreferenceCriteriaConverter(), new PreferenceCriteriaComparer()).HasColumnType("nvarchar(max)").IsRequired();

    public static PropertyBuilder<List<TEnum>> StoreAsEnumList<TEnum>(this PropertyBuilder<List<TEnum>> builder)
        where TEnum : struct, Enum =>
        builder.HasConversion(new EnumListConverter<TEnum>(), new EnumListComparer<TEnum>()).HasMaxLength(200).IsRequired();
}
