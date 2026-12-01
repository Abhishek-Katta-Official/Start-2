namespace Matrimony.Admin.DTOs.Requests;

public sealed record OpenBackOfficeCaseRequest(string Type, Guid? MemberUserId, string? Summary, decimal? Amount);
