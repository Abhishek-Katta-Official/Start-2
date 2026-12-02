namespace Matrimony.Member.DTOs.Responses;

public sealed record MyMembershipResponse(
    MemberDetailsResponse Details,
    MemberUserResponse? MyLink,
    IReadOnlyList<MemberAccessGrantResponse> MyGrants,
    IReadOnlyList<MemberUserResponse> LinkedUsers,
    IReadOnlyList<MemberStatusHistoryResponse> RecentHistory);
