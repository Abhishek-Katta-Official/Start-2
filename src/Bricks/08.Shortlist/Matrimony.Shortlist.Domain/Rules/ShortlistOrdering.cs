namespace Matrimony.Shortlist.Domain.Rules;

public static class ShortlistOrdering
{
    public static int PositionOf(IReadOnlyList<Guid> orderedIds, Guid id, int currentPosition) =>
        orderedIds.ToList().IndexOf(id) is var index and >= 0 ? index : orderedIds.Count + currentPosition;
}
