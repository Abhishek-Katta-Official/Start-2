namespace Matrimony.Verification.DTOs.Responses;

public sealed record VerificationRequestResponse(Guid Id, string Status, DateTimeOffset CreatedOn);
