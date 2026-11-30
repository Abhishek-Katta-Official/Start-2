using System.ComponentModel;
using Matrimony.Member.BusinessLogicServices.Interfaces;
using Matrimony.Member.DTOs.Responses;
using ModelContextProtocol.Server;

namespace Matrimony.Member.Mcp.Tools;

[McpServerToolType]
public sealed class MemberTools(IMemberAccountService service)
{
    [McpServerTool(Name = "member_list", ReadOnly = true)]
    [Description("Lists every member account with matchmaking path, branch and matchmaker.")]
    public Task<IReadOnlyList<MemberAccountResponse>> ListAsync(CancellationToken cancellationToken) =>
        service.ListAsync(cancellationToken);

    [McpServerTool(Name = "member_find", ReadOnly = true)]
    [Description("Finds one member account by its id.")]
    public Task<MemberAccountResponse?> FindAsync(
        [Description("The member account id.")] Guid id,
        CancellationToken cancellationToken) =>
        service.FindAsync(id, cancellationToken);

    [McpServerTool(Name = "member_list_assigned", ReadOnly = true)]
    [Description("Lists the members assigned to a matchmaker.")]
    public Task<IReadOnlyList<MemberAccountResponse>> ListAssignedAsync(
        [Description("The matchmaker id.")] Guid matchmakerId,
        CancellationToken cancellationToken) =>
        service.ListAssignedAsync(matchmakerId, cancellationToken);

    [McpServerTool(Name = "member_calculate_statistics", ReadOnly = true)]
    [Description("Calculates total, active and closed member counts.")]
    public Task<MemberAccountStatisticsResponse> CalculateStatisticsAsync(CancellationToken cancellationToken) =>
        service.CalculateStatisticsAsync(cancellationToken);
}
