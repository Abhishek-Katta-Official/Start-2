namespace Matrimony.SharedKernel.Extensions;

public static class RequiredFields
{
    public static IReadOnlyList<string> ListMissing(params (string Label, object? Value)[] fields) =>
        fields.Where(field => IsMissing(field.Value)).Select(field => field.Label).ToList();

    public static bool AreAllPresent(params object?[] values) => !values.Any(IsMissing);

    private static bool IsMissing(object? value) => value is null || value is string text && text.IsBlank();
}
