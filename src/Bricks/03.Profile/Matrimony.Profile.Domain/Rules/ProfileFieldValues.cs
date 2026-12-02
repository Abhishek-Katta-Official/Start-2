namespace Matrimony.Profile.Domain.Rules;

public static class ProfileFieldValues
{
    public static bool IsFilled(object? value) => value switch
    {
        null => false,
        string text => !string.IsNullOrWhiteSpace(text),
        bool flag => flag,
        int count => count > 0,
        _ => true,
    };

    public static decimal? ToNumber(object? value) => value switch
    {
        int number => number,
        decimal amount => amount,
        _ => null,
    };
}
