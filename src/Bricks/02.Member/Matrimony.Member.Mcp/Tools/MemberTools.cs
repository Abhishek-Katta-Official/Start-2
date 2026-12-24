using System.ComponentModel;
using Matrimony.Member.BusinessLogicServices.Helpers;
using Matrimony.Member.BusinessLogicServices.Interfaces;
using Matrimony.Member.DTOs.Requests;
using Matrimony.Member.DTOs.Responses;
using ModelContextProtocol.Server;

namespace Matrimony.Member.Mcp.Tools;

[McpServerToolType]
public sealed class MemberTools(IMemberAccountService service, IMemberLifecycleService lifecycle)
{
    [McpServerTool(Name = "member_list", ReadOnly = true)]
    [Description("Lists every member account with member number, type, status, matchmaking path, branch and matchmaker.")]
    public Task<IReadOnlyList<MemberAccountResponse>> ListAsync(CancellationToken cancellationToken) =>
        service.ListAsync(MemberActors.System, cancellationToken);

    [McpServerTool(Name = "member_find", ReadOnly = true)]
    [Description("Finds one member by its id, with primary manager, bureau, branch, registration, tags and available lifecycle actions.")]
    public Task<MemberDetailsResponse> FindAsync(
        [Description("The member id.")] Guid id,
        CancellationToken cancellationToken) =>
        service.FindDetailsAsync(MemberActors.System, id, cancellationToken);

    [McpServerTool(Name = "member_find_by_number", ReadOnly = true)]
    [Description("Finds one member by member number, for example MBR-000125 or HYD-MBR-000001.")]
    public Task<MemberDetailsResponse> FindByNumberAsync(
        [Description("The member number.")] string memberNumber,
        CancellationToken cancellationToken) =>
        service.FindByNumberAsync(MemberActors.System, memberNumber, cancellationToken);

    [McpServerTool(Name = "member_search", ReadOnly = true)]
    [Description("Searches members with server-side filters, sorting and paging.")]
    public Task<MemberSearchResponse> SearchAsync(
        [Description("Member number, public id or bureau reference to look for.")] string? text,
        [Description("Status: Pending, Incomplete, Active, Inactive, Suspended, ClosureRequested, DeletionRequested, Closed or Merged.")] string? status,
        [Description("Member type: Individual, FamilyManaged or BureauCreated.")] string? memberType,
        [Description("Page number, starting at 1.")] int? page,
        CancellationToken cancellationToken) =>
        service.SearchAsync(MemberActors.System, new MemberSearchRequest(text, memberType, status, null, null, null, null, null, null, null, null, true, null, null, page, 25), cancellationToken);

    [McpServerTool(Name = "member_list_status_history", ReadOnly = true)]
    [Description("Lists the lifecycle status history of one member, newest first.")]
    public Task<IReadOnlyList<MemberStatusHistoryResponse>> ListStatusHistoryAsync(
        [Description("The member id.")] Guid id,
        CancellationToken cancellationToken) =>
        lifecycle.ListStatusHistoryAsync(MemberActors.System, id, cancellationToken);

    [McpServerTool(Name = "member_list_assigned", ReadOnly = true)]
    [Description("Lists the members assigned to a matchmaker.")]
    public Task<IReadOnlyList<MemberAccountResponse>> ListAssignedAsync(
        [Description("The matchmaker id.")] Guid matchmakerId,
        CancellationToken cancellationToken) =>
        service.ListAssignedAsync(MemberActors.System, matchmakerId, cancellationToken);

    [McpServerTool(Name = "member_calculate_statistics", ReadOnly = true)]
    [Description("Calculates total, active and closed member counts.")]
    public Task<MemberAccountStatisticsResponse> CalculateStatisticsAsync(CancellationToken cancellationToken) =>
        service.CalculateStatisticsAsync(cancellationToken);
}
