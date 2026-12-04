using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Search.Infrastructure.Persistence.Conversions;

public static class SearchPropertyConventions
{
    public static PropertyBuilder<List<TValue>> StoreAsJsonList<TValue>(this PropertyBuilder<List<TValue>> builder) =>
        builder.HasConversion(new JsonListConverter<TValue>(), new JsonListComparer<TValue>()).HasColumnType("nvarchar(max)").IsRequired();
}
