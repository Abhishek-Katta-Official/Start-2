using Matrimony.PrivacySafety.Domain.Entities;
using Matrimony.PrivacySafety.Domain.Enums;
using Matrimony.PrivacySafety.Domain.Values;
using Matrimony.PrivacySafety.DTOs.Requests;
using Matrimony.SharedKernel;
using Matrimony.SharedKernel.Extensions;

namespace Matrimony.PrivacySafety.BusinessLogicServices.Mappers;

public static class ConsentCaptureMapper
{
    public static ConsentCapture MapToCapture(this CaptureConsentRequest request, Guid subjectUserId, Guid capturedByUserId, ConsentPurpose purpose) =>
        new(
            subjectUserId,
            purpose.Code,
            request.IsGranted,
            EnumReader.Read<ConsentCaptureChannel>(request.Channel, "Channel"),
            purpose.CurrentTextVersion,
            capturedByUserId,
            request.EvidenceReference.TrimToNull(),
            purpose.ValidityDays);
}
