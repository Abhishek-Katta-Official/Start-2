namespace Matrimony.Member.DTOs.Requests;

public sealed record CreateDeletionRequest(string RequestType, string ReasonCode, string? Remarks);
