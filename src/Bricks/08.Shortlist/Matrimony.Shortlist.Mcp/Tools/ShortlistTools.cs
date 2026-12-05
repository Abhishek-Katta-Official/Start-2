using System.ComponentModel;
using Matrimony.Shortlist.BusinessLogicServices.Interfaces;
using Matrimony.Shortlist.DTOs.Requests;
using Matrimony.Shortlist.DTOs.Responses;
using ModelContextProtocol.Server;

namespace Matrimony.Shortlist.Mcp.Tools;

[McpServerToolType]
public sealed class ShortlistTools(
    IShortlistService shortlists,
    IShortlistSettingsService settings,
    IMemberShortlistService lists,
    IShortlistItemService items,
    IShortlistReminderService reminders,
    IShortlistComparisonService comparisons)
{
    [McpServerTool(Name = "shortlist_list", ReadOnly = true)]
    [Description("Lists a member's default private shortlist with each candidate's summary and note, and the member's shortlist limit.")]
    public Task<ShortlistResponse> ListAsync(
        [Description("The member's user id.")] Guid memberUserId,
        CancellationToken cancellationToken) =>
        shortlists.ListAsync(memberUserId, cancellationToken);

    [McpServerTool(Name = "shortlist_list_lists", ReadOnly = true)]
    [Description("Lists a member's named shortlists with candidate counts, status and last activity.")]
    public Task<IReadOnlyList<ShortlistSummaryResponse>> ListListsAsync(
        [Description("The member's user id.")] Guid memberUserId,
        CancellationToken cancellationToken) =>
        lists.ListAsync(memberUserId, cancellationToken);

    [McpServerTool(Name = "shortlist_list_items", ReadOnly = true)]
    [Description("Lists the candidates saved in one of a member's shortlists, with priority, review status, tags and counts of notes and open reminders.")]
    public Task<ShortlistItemsResponse> ListItemsAsync(
        [Description("The member's user id.")] Guid memberUserId,
        [Description("The shortlist id.")] Guid shortlistId,
        CancellationToken cancellationToken) =>
        items.ListAsync(memberUserId, shortlistId, null, cancellationToken);

    [McpServerTool(Name = "shortlist_list_reminders", ReadOnly = true)]
    [Description("Lists a member's open shortlist reminders.")]
    public Task<IReadOnlyList<ShortlistReminderResponse>> ListRemindersAsync(
        [Description("The member's user id.")] Guid memberUserId,
        CancellationToken cancellationToken) =>
        reminders.ListAsync(memberUserId, false, cancellationToken);

    [McpServerTool(Name = "shortlist_compare", ReadOnly = true)]
    [Description("Compares saved candidates side by side using only the profile fields the member may see; compatibility comes from Matching.")]
    public Task<ShortlistComparisonResponse> CompareAsync(
        [Description("The member's user id.")] Guid memberUserId,
        [Description("The shortlist item ids to compare.")] IReadOnlyList<Guid> shortlistItemIds,
        CancellationToken cancellationToken) =>
        comparisons.CompareAsync(memberUserId, new ShortlistComparisonRequest(shortlistItemIds), cancellationToken);

    [McpServerTool(Name = "shortlist_read_settings", ReadOnly = true)]
    [Description("Reads the shortlist settings: size limits for free and paid members, notes, tags, comparison and reminder limits.")]
    public Task<ShortlistSettingsResponse> ReadSettingsAsync(CancellationToken cancellationToken) =>
        settings.ReadAsync(cancellationToken);

    [McpServerTool(Name = "shortlist_calculate_statistics", ReadOnly = true)]
    [Description("Counts all shortlist entries.")]
    public Task<ShortlistEntryStatisticsResponse> CalculateStatisticsAsync(CancellationToken cancellationToken) =>
        shortlists.CalculateStatisticsAsync(cancellationToken);
}
