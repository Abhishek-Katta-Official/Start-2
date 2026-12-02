using Matrimony.Profile.Domain.Enums;
using Matrimony.Profile.Domain.Values;
using Matrimony.SharedKernel;

namespace Matrimony.Profile.Domain.Entities;

public sealed class ProfileDocument : AuditableEntity
{
    private ProfileDocument()
    {
    }

    public Guid ProfileId { get; private set; }

    public Guid OwnerUserId { get; private set; }

    public ProfileDocumentType DocumentType { get; private set; }

    public string StorageKey { get; private set; } = string.Empty;

    public string FileName { get; private set; } = string.Empty;

    public string ContentType { get; private set; } = string.Empty;

    public long SizeInBytes { get; private set; }

    public ApprovalStatus ApprovalStatus { get; private set; }

    public DateTimeOffset UploadedOn { get; private set; }

    public Guid UploadedByUserId { get; private set; }

    public DateTimeOffset? ReviewedOn { get; private set; }

    public Guid? ReviewedByUserId { get; private set; }

    public string? RejectionReason { get; private set; }

    public static ProfileDocument Upload(MemberProfile profile, ProfileDocumentType documentType, ProfileUploadFile file, Guid uploadedByUserId, DateTimeOffset now) => new()
    {
        ProfileId = profile.Id,
        OwnerUserId = profile.OwnerUserId,
        DocumentType = documentType,
        StorageKey = file.StorageKey,
        FileName = file.FileName,
        ContentType = file.ContentType,
        SizeInBytes = file.SizeInBytes,
        ApprovalStatus = ApprovalStatus.Pending,
        UploadedOn = now,
        UploadedByUserId = uploadedByUserId
    };

    public void Approve(Guid reviewerUserId, DateTimeOffset now) => (ApprovalStatus, ReviewedOn, ReviewedByUserId, RejectionReason) = (ApprovalStatus.Approved, now, reviewerUserId, null);

    public void Reject(Guid reviewerUserId, string reason, DateTimeOffset now) => (ApprovalStatus, ReviewedOn, ReviewedByUserId, RejectionReason) = (ApprovalStatus.Rejected, now, reviewerUserId, reason);
}
