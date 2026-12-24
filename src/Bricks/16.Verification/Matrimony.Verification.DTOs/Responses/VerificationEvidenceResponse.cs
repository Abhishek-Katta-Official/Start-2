namespace Matrimony.Verification.DTOs.Responses;

public sealed record VerificationEvidenceResponse(Guid Id, string FileName, string ContentType, long SizeInBytes, DateTimeOffset UploadedOn, bool IsDeleted);
