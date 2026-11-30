namespace Matrimony.SharedKernel;

public static class EnumReader
{
    public static TEnum Read<TEnum>(string? value, string fieldName)
        where TEnum : struct, Enum =>
        Enum.TryParse<TEnum>(value, ignoreCase: true, out var result) && Enum.IsDefined(result)
            ? result
            : throw new BusinessRuleException(
                "validation.invalid_value",
                $"{fieldName} must be one of: {string.Join(", ", Enum.GetNames<TEnum>())}.");

    public static TEnum? ReadOptional<TEnum>(string? value, string fieldName)
        where TEnum : struct, Enum =>
        string.IsNullOrWhiteSpace(value) ? null : Read<TEnum>(value, fieldName);
}
