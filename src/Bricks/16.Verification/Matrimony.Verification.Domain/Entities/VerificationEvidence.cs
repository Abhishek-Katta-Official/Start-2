using Matrimony.SharedKernel;
using Matrimony.Verification.Domain.Values;

namespace Matrimony.Verification.Domain.Entities;

public sealed class VerificationEvidence : AuditableEntity
{
    private VerificationEvidence()
    {
    }

    public Guid VerificationCaseId { get; private set; }

    public string? StorageKey { get; private set; }

    public string FileName { get; private set; } = string.Empty;

    public string ContentType { get; private set; } = string.Empty;

    public long SizeInBytes { get; private set; }

    public string Checksum { get; private set; } = string.Empty;

    public string ScannerName { get; private set; } = string.Empty;

    public Guid UploadedByUserId { get; private set; }

    public DateTimeOffset UploadedOn { get; private set; }

    public DateTimeOffset? PurgedOn { get; private set; }

    public static VerificationEvidence Add(Guid verificationCaseId, StoredEvidence file, Guid uploadedByUserId, DateTimeOffset now) => new()
    {
        VerificationCaseId = verificationCaseId,
        StorageKey = file.StorageKey,
        FileName = file.FileName,
        ContentType = file.ContentType,
        SizeInBytes = file.SizeInBytes,
        Checksum = file.Checksum,
        ScannerName = file.ScannerName,
        UploadedByUserId = uploadedByUserId,
        UploadedOn = now
    };

    public void MarkPurged(DateTimeOffset now) => (StorageKey, PurgedOn) = (null, now);
}
