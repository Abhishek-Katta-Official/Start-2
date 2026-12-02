using Matrimony.Profile.Domain.Enums;
using Matrimony.Profile.Domain.Values;
using Matrimony.SharedKernel;

namespace Matrimony.Profile.Domain.Entities;

public sealed class ProfileMedia : AuditableEntity
{
    private ProfileMedia()
    {
    }

    public Guid ProfileId { get; private set; }

    public Guid OwnerUserId { get; private set; }

    public ProfileMediaType MediaType { get; private set; }

    public string StorageKey { get; private set; } = string.Empty;

    public string FileName { get; private set; } = string.Empty;

    public string ContentType { get; private set; } = string.Empty;

    public long SizeInBytes { get; private set; }

    public bool IsPrimary { get; private set; }

    public int DisplayOrder { get; private set; }

    public ApprovalStatus ApprovalStatus { get; private set; }

    public MediaVisibility Visibility { get; private set; }

    public DateTimeOffset UploadedOn { get; private set; }

    public Guid UploadedByUserId { get; private set; }

    public DateTimeOffset? ReviewedOn { get; private set; }

    public Guid? ReviewedByUserId { get; private set; }

    public string? RejectionReason { get; private set; }

    public bool IsApproved => ApprovalStatus == ApprovalStatus.Approved;

    public static ProfileMedia Upload(MemberProfile profile, ProfileMediaType mediaType, ProfileUploadFile file, int displayOrder, Guid uploadedByUserId, DateTimeOffset now) => new()
    {
        ProfileId = profile.Id,
        OwnerUserId = profile.OwnerUserId,
        MediaType = mediaType,
        StorageKey = file.StorageKey,
        FileName = file.FileName,
        ContentType = file.ContentType,
        SizeInBytes = file.SizeInBytes,
        DisplayOrder = displayOrder,
        ApprovalStatus = ApprovalStatus.Pending,
        Visibility = MediaVisibility.Registered,
        UploadedOn = now,
        UploadedByUserId = uploadedByUserId
    };

    public void Approve(Guid reviewerUserId, DateTimeOffset now) => (ApprovalStatus, ReviewedOn, ReviewedByUserId, RejectionReason) = (ApprovalStatus.Approved, now, reviewerUserId, null);

    public void Reject(Guid reviewerUserId, string reason, DateTimeOffset now) => (ApprovalStatus, ReviewedOn, ReviewedByUserId, RejectionReason, IsPrimary) = (ApprovalStatus.Rejected, now, reviewerUserId, reason, false);

    public void ChangeVisibility(MediaVisibility visibility) => Visibility = visibility;

    public void MarkPrimary(bool isPrimary) => IsPrimary = isPrimary;

    public void MoveTo(int displayOrder) => DisplayOrder = displayOrder;
}
