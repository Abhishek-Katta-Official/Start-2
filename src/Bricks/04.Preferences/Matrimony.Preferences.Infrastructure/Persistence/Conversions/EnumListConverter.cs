using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Matrimony.Preferences.Infrastructure.Persistence.Conversions;

public sealed class EnumListConverter<TEnum>() : ValueConverter<List<TEnum>, string>(
    values => string.Join(',', values),
    text => text.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(Enum.Parse<TEnum>).ToList())
    where TEnum : struct, Enum;
