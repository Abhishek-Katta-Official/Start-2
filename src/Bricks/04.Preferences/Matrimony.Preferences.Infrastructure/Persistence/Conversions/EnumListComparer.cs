using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace Matrimony.Preferences.Infrastructure.Persistence.Conversions;

public sealed class EnumListComparer<TEnum>() : ValueComparer<List<TEnum>>(
    (first, second) => first!.SequenceEqual(second!),
    values => string.Join(',', values).GetHashCode(),
    values => values.ToList())
    where TEnum : struct, Enum;
