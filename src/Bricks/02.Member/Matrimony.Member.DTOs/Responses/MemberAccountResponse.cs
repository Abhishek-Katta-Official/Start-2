namespace Matrimony.Member.DTOs.Responses;

public sealed record MemberAccountResponse(Guid Id, string Status, DateTimeOffset CreatedOn);
