namespace Matrimony.SharedKernel.Extensions;

public static class DateExtensions
{
    public static DateOnly ToDateOnly(this DateTimeOffset value) => DateOnly.FromDateTime(value.UtcDateTime);

    public static int CalculateAgeOn(this DateOnly birthDate, DateOnly today)
    {
        var age = today.Year - birthDate.Year;
        return birthDate > today.AddYears(-age) ? age - 1 : age;
    }
}
