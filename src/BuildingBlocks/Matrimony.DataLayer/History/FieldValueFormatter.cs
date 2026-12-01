using System.Collections;
using System.Globalization;
using System.Text.Json;

namespace Matrimony.DataLayer.History;

public static class FieldValueFormatter
{
    public static string? Format(object? value) => value switch
    {
        null => null,
        string text => text,
        DateOnly date => date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
        DateTimeOffset moment => moment.ToString("O", CultureInfo.InvariantCulture),
        Enum member => member.ToString(),
        IFormattable formattable => formattable.ToString(null, CultureInfo.InvariantCulture),
        IEnumerable items => JsonSerializer.Serialize(items),
        _ => value.ToString()
    };
}
