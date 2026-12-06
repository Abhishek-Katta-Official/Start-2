namespace Matrimony.PrivacySafety.DTOs.Responses;

public sealed record PrivacySafetyStatisticsResponse(int OpenModerationCases, int RestrictionsInForce, int PendingApprovals, int OpenDataSubjectRequests, int ActiveBlocks);
