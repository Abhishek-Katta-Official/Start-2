using Matrimony.Profile.Domain.Sections;

namespace Matrimony.Profile.Domain.Rules;

public static class IncomeRules
{
    public static CareerDetails EnsureValid(CareerDetails details)
    {
        FieldChecks.EnsureAll(
            (details.IncomeMinimum is < 0 || details.IncomeMaximum is < 0, "career.incomeMinimum", "Income cannot be negative."),
            (details.IncomeMinimum > details.IncomeMaximum, "career.incomeMaximum", "The maximum income must be at least the minimum income."),
            (details.IncomeCurrency is { } currency && (currency.Length != 3 || !currency.All(char.IsAsciiLetterUpper)), "career.incomeCurrency", "Use a three-letter currency code such as INR or USD."),
            ((details.IncomeMinimum ?? details.IncomeMaximum) is not null && details.IncomeCurrency is null, "career.incomeCurrency", "Choose the currency of the income."));
        return details;
    }
}
