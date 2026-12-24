namespace Matrimony.Branch.Domain.Values;

public sealed record OpeningSpan(DateTime Start, DateTime End)
{
    public bool Contains(DateTime moment) => Start <= moment && moment < End;
}
