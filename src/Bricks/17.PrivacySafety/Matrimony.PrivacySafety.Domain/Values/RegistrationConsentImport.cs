using Matrimony.PrivacySafety.Domain.Enums;

namespace Matrimony.PrivacySafety.Domain.Values;

public sealed record RegistrationConsentImport(
    Guid SubjectUserId,
    Guid CapturedByUserId,
    ConsentCaptureChannel Channel,
    IReadOnlyList<RegistrationConsentDecision> Decisions,
    DateTimeOffset CapturedOn,
    string EvidenceReference);
