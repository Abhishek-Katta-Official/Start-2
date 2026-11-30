namespace Matrimony.Verification.DTOs.Responses;

public sealed record VerificationRequestStatisticsResponse(int TotalCount, int ActiveCount, int ArchivedCount);
