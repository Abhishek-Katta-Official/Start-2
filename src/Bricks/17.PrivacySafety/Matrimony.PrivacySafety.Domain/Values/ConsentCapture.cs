using Matrimony.PrivacySafety.Domain.Enums;

namespace Matrimony.PrivacySafety.Domain.Values;

public sealed record ConsentCapture(Guid SubjectUserId, string PurposeCode, bool IsGranted, ConsentCaptureChannel Channel, int TextVersion, Guid CapturedByUserId, string? EvidenceReference, int? ValidityDays);
