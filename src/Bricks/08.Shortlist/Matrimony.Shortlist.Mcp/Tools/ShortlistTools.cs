using System.ComponentModel;
using Matrimony.Shortlist.BusinessLogicServices.Interfaces;
using Matrimony.Shortlist.DTOs.Responses;
using ModelContextProtocol.Server;

namespace Matrimony.Shortlist.Mcp.Tools;

[McpServerToolType]
public sealed class ShortlistTools(IShortlistService shortlists, IShortlistSettingsService settings)
{
    [McpServerTool(Name = "shortlist_list", ReadOnly = true)]
    [Description("Lists a member's private shortlist with each candidate's summary and note, and the member's shortlist limit.")]
    public Task<ShortlistResponse> ListAsync(
        [Description("The member's user id.")] Guid memberUserId,
        CancellationToken cancellationToken) =>
        shortlists.ListAsync(memberUserId, cancellationToken);

    [McpServerTool(Name = "shortlist_read_settings", ReadOnly = true)]
    [Description("Reads the shortlist size limits for free and paid members.")]
    public Task<ShortlistSettingsResponse> ReadSettingsAsync(CancellationToken cancellationToken) =>
        settings.ReadAsync(cancellationToken);

    [McpServerTool(Name = "shortlist_calculate_statistics", ReadOnly = true)]
    [Description("Counts all shortlist entries.")]
    public Task<ShortlistEntryStatisticsResponse> CalculateStatisticsAsync(CancellationToken cancellationToken) =>
        shortlists.CalculateStatisticsAsync(cancellationToken);
}
