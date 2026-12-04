namespace Matrimony.Interest.DTOs.Responses;

public sealed record InterestNextActionsResponse(bool ChatAvailable, bool ContactDetailsAvailable)
{
    public static readonly InterestNextActionsResponse None = new(false, false);
}
