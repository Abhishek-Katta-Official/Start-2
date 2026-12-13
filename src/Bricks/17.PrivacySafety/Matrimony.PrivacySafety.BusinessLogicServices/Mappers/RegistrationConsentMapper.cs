using Matrimony.PrivacySafety.Domain.Entities;
using Matrimony.PrivacySafety.Domain.Enums;
using Matrimony.PrivacySafety.Domain.Rules;
using Matrimony.PrivacySafety.Domain.Values;

namespace Matrimony.PrivacySafety.BusinessLogicServices.Mappers;

public static class RegistrationConsentMapper
{
    public static ConsentCapture MapToCapture(this RegistrationConsentImport import, RegistrationConsentDecision decision, ConsentPurpose purpose) =>
        new(import.SubjectUserId, purpose.Code, decision.IsGranted, import.Channel, purpose.CurrentTextVersion, import.CapturedByUserId, import.EvidenceReference, purpose.ValidityDays);

    public static RegistrationConsentImport MapToBackfillImport(this IReadOnlyList<string> activeMemberConsents, Guid subjectUserId, DateTimeOffset now) =>
        new(subjectUserId, subjectUserId, ConsentCaptureChannel.Web, RegistrationConsentRules.DecisionsFor(activeMemberConsents.Select(consentType => (consentType, true))), now, RegistrationConsentRules.BackfillEvidence);
}
