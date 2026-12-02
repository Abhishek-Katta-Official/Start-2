namespace Matrimony.Member.DTOs.Responses;

public sealed record MemberDetailsResponse(
    MemberAccountResponse Member,
    MemberUserResponse? PrimaryManager,
    MemberTenantResponse? PrimaryTenant,
    Guid? CurrentBranchId,
    MemberRegistrationResponse? Registration,
    IReadOnlyList<string> Tags,
    IReadOnlyList<string> AvailableActions,
    IReadOnlyList<string> AllowedOperations,
    string AccessRole);
