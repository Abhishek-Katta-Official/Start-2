namespace Matrimony.PrivacySafety.DTOs.Requests;

public sealed record CaptureConsentRequest(string PurposeCode, bool IsGranted, string Channel, string? EvidenceReference);
