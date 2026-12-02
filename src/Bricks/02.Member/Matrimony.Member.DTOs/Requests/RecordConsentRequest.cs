namespace Matrimony.Member.DTOs.Requests;

public sealed record RecordConsentRequest(string ConsentType, bool IsGranted, string? ConsentVersion, string? Channel, string? EvidenceReference);
