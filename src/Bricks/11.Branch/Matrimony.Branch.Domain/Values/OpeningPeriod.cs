namespace Matrimony.Branch.Domain.Values;

public sealed record OpeningPeriod(DayOfWeek Day, TimeOnly OpensAt, TimeOnly ClosesAt)
{
    public bool IsOvernight => ClosesAt <= OpensAt;

    public OpeningSpan On(DateOnly date) => new(date.ToDateTime(OpensAt), date.AddDays(IsOvernight ? 1 : 0).ToDateTime(ClosesAt));
}
