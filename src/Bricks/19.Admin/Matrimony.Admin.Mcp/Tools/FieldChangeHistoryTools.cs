using System.ComponentModel;
using Matrimony.Admin.BusinessLogicServices.Interfaces;
using Matrimony.Admin.DTOs.Requests;
using Matrimony.Admin.DTOs.Responses;
using ModelContextProtocol.Server;

namespace Matrimony.Admin.Mcp.Tools;

[McpServerToolType]
public sealed class FieldChangeHistoryTools(IFieldChangeHistoryService service)
{
    [McpServerTool(Name = "admin_list_history", ReadOnly = true)]
    [Description("Lists field-level changes to member records (profile, account, partner preferences), newest first.")]
    public Task<IReadOnlyList<FieldChangeResponse>> ListHistoryAsync(
        [Description("Only changes to this member's records (user id).")] Guid? memberUserId,
        [Description("Only changes made by this user id.")] string? changedBy,
        [Description("Maximum number of changes (1-500, default 100).")] int? take,
        CancellationToken cancellationToken) =>
        service.ListAsync(new FieldChangeHistoryRequest(memberUserId, changedBy, null, take), cancellationToken);
}
