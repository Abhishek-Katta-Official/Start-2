using System.ComponentModel;
using Matrimony.Member.BusinessLogicServices.Interfaces;
using Matrimony.Member.DTOs.Responses;
using ModelContextProtocol.Server;

namespace Matrimony.Member.Mcp.Tools;

[McpServerToolType]
public sealed class MemberTools(IMemberAccountService service)
{
    [McpServerTool(Name = "member_list", ReadOnly = true)]
    [Description("Lists every member account record in the Member brick.")]
    public Task<IReadOnlyList<MemberAccountResponse>> ListAsync(CancellationToken cancellationToken) =>
        service.ListAsync(cancellationToken);

    [McpServerTool(Name = "member_find", ReadOnly = true)]
    [Description("Finds one member account record by its id.")]
    public Task<MemberAccountResponse?> FindAsync(
        [Description("The member account id.")] Guid id,
        CancellationToken cancellationToken) =>
        service.FindAsync(id, cancellationToken);

    [McpServerTool(Name = "member_create", Destructive = false)]
    [Description("Creates a new member account record in the Pending status.")]
    public Task<MemberAccountResponse> CreateAsync(CancellationToken cancellationToken) =>
        service.CreateAsync(cancellationToken);

    [McpServerTool(Name = "member_calculate_statistics", ReadOnly = true)]
    [Description("Calculates total, active and archived member account counts.")]
    public Task<MemberAccountStatisticsResponse> CalculateStatisticsAsync(CancellationToken cancellationToken) =>
        service.CalculateStatisticsAsync(cancellationToken);
}
