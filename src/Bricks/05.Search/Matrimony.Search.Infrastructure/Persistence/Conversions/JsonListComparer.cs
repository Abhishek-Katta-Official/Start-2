using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace Matrimony.Search.Infrastructure.Persistence.Conversions;

public sealed class JsonListComparer<TValue>() : ValueComparer<List<TValue>>(
    (first, second) => SearchJson.Write(first!) == SearchJson.Write(second!),
    values => SearchJson.Write(values).GetHashCode(),
    values => SearchJson.Read<TValue>(SearchJson.Write(values)));
