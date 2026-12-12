using Matrimony.Profile.Domain.Enums;

namespace Matrimony.Profile.Domain.Values;

public sealed record PhotoViewerRelation(bool IsConnected, PhotoRequestStanding Standing, Guid? RequestId)
{
    public static readonly PhotoViewerRelation Stranger = new(false, PhotoRequestStanding.None, null);

    public bool HasApprovedRequest => Standing == PhotoRequestStanding.Approved;
}
