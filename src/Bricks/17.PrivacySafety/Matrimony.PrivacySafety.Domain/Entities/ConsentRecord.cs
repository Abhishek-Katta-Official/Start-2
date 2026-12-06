using Matrimony.PrivacySafety.Domain.Enums;
using Matrimony.PrivacySafety.Domain.Values;
using Matrimony.SharedKernel;

namespace Matrimony.PrivacySafety.Domain.Entities;

public sealed class ConsentRecord : AuditableEntity
{
    private ConsentRecord()
    {
    }

    public Guid SubjectUserId { get; private set; }

    public string PurposeCode { get; private set; } = string.Empty;

    public ConsentCaptureChannel Channel { get; private set; }

    public ConsentStatus Status { get; private set; }

    public int TextVersion { get; private set; }

    public DateTimeOffset CapturedOn { get; private set; }

    public Guid CapturedByUserId { get; private set; }

    public string? EvidenceReference { get; private set; }

    public DateTimeOffset? ExpiresOn { get; private set; }

    public DateTimeOffset? WithdrawnOn { get; private set; }

    public static ConsentRecord Capture(ConsentCapture capture, DateTimeOffset now) =>
        new()
        {
            SubjectUserId = capture.SubjectUserId,
            PurposeCode = capture.PurposeCode,
            Channel = capture.Channel,
            Status = capture.IsGranted ? ConsentStatus.Granted : ConsentStatus.Denied,
            TextVersion = capture.TextVersion,
            CapturedOn = now,
            CapturedByUserId = capture.CapturedByUserId,
            EvidenceReference = capture.EvidenceReference,
            ExpiresOn = capture.IsGranted && capture.ValidityDays is { } days ? now.AddDays(days) : null,
        };

    public bool IsActiveOn(DateTimeOffset now) => Status == ConsentStatus.Granted && (ExpiresOn is null || ExpiresOn > now);

    public ConsentStatus ReadStatusOn(DateTimeOffset now) => Status == ConsentStatus.Granted && ExpiresOn <= now ? ConsentStatus.Expired : Status;

    public void Withdraw(DateTimeOffset now) => (Status, WithdrawnOn) = (ConsentStatus.Withdrawn, now);
}
