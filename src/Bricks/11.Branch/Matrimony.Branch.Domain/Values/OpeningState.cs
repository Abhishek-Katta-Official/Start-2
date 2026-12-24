namespace Matrimony.Branch.Domain.Values;

public sealed record OpeningState(bool IsOpen, DateTimeOffset? ChangesOn)
{
    public static readonly OpeningState Unknown = new(false, null);
}
