using System.ComponentModel;
using Matrimony.Identity.BusinessLogicServices.Interfaces;
using Matrimony.Identity.DTOs.Responses;
using ModelContextProtocol.Server;

namespace Matrimony.Identity.Mcp.Tools;

[McpServerToolType]
public sealed class IdentityTools(IUserAccountService service)
{
    [McpServerTool(Name = "identity_list", ReadOnly = true)]
    [Description("Lists every user account with phone number, role and status.")]
    public Task<IReadOnlyList<UserAccountResponse>> ListAsync(CancellationToken cancellationToken) =>
        service.ListAsync(cancellationToken);

    [McpServerTool(Name = "identity_find", ReadOnly = true)]
    [Description("Finds one user account by its id.")]
    public Task<UserAccountResponse?> FindAsync(
        [Description("The user account id.")] Guid id,
        CancellationToken cancellationToken) =>
        service.FindAsync(id, cancellationToken);

    [McpServerTool(Name = "identity_calculate_statistics", ReadOnly = true)]
    [Description("Calculates total, active and locked user account counts.")]
    public Task<UserAccountStatisticsResponse> CalculateStatisticsAsync(CancellationToken cancellationToken) =>
        service.CalculateStatisticsAsync(cancellationToken);
}
