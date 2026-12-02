namespace Matrimony.Member.DTOs.Responses;

public sealed record InvitationResponse(MemberUserResponse Link, string InvitationCode);
