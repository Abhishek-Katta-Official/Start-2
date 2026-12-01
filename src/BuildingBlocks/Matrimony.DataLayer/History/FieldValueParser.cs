using System.Globalization;
using System.Text.Json;
using Matrimony.SharedKernel;

namespace Matrimony.DataLayer.History;

public static class FieldValueParser
{
    public static object? Parse(string? value, Type targetType) =>
        value is null ? null : ParseValue(value, Nullable.GetUnderlyingType(targetType) ?? targetType);

    private static object ParseValue(string value, Type type) => type switch
    {
        _ when type == typeof(string) => value,
        _ when type.IsEnum => Enum.Parse(type, value),
        _ when type == typeof(DateOnly) => DateOnly.ParseExact(value, "yyyy-MM-dd", CultureInfo.InvariantCulture),
        _ when type == typeof(DateTimeOffset) => DateTimeOffset.Parse(value, CultureInfo.InvariantCulture),
        _ when type == typeof(Guid) => Guid.Parse(value),
        _ when typeof(IConvertible).IsAssignableFrom(type) => Convert.ChangeType(value, type, CultureInfo.InvariantCulture),
        _ => JsonSerializer.Deserialize(value, type) ?? throw new BusinessRuleException("history.unreadable_value", "The old value can't be restored.")
    };
}
