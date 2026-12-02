using Matrimony.Member.Domain.Enums;
using Matrimony.Member.Domain.Values;
using Matrimony.SharedKernel;

namespace Matrimony.Member.Domain.Entities;

public sealed class MemberConsent : AuditableEntity
{
    private MemberConsent()
    {
    }

    public Guid MemberId { get; private set; }

    public ConsentType ConsentType { get; private set; }

    public string ConsentVersion { get; private set; } = string.Empty;

    public bool IsGranted { get; private set; }

    public DateTimeOffset CapturedOn { get; private set; }

    public DateTimeOffset? WithdrawnOn { get; private set; }

    public Guid? CapturedByUserId { get; private set; }

    public ConsentChannel CaptureChannel { get; private set; }

    public string? EvidenceReference { get; private set; }

    public static MemberConsent Capture(Guid memberId, ConsentType type, string version, bool isGranted, ConsentChannel channel, string? evidenceReference, ChangeContext context) => new()
    {
        MemberId = memberId,
        ConsentType = type,
        ConsentVersion = version,
        IsGranted = isGranted,
        CapturedOn = context.Now,
        WithdrawnOn = isGranted ? null : context.Now,
        CapturedByUserId = context.ActorUserId,
        CaptureChannel = channel,
        EvidenceReference = evidenceReference
    };

    public void MoveTo(Guid memberId) => MemberId = memberId;
}
