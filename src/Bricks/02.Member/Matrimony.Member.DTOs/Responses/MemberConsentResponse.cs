namespace Matrimony.Member.DTOs.Responses;

public sealed record MemberConsentResponse(Guid Id, string ConsentType, string ConsentVersion, bool IsGranted, DateTimeOffset CapturedOn, DateTimeOffset? WithdrawnOn, Guid? CapturedByUserId, string CaptureChannel, string? EvidenceReference);
