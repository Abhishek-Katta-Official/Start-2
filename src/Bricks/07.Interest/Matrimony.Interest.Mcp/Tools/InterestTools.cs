using System.ComponentModel;
using Matrimony.Interest.BusinessLogicServices.Interfaces;
using Matrimony.Interest.DTOs.Responses;
using ModelContextProtocol.Server;

namespace Matrimony.Interest.Mcp.Tools;

[McpServerToolType]
public sealed class InterestTools(IInterestService interests, IEngagementSettingsService settings)
{
    [McpServerTool(Name = "interest_list_inbox", ReadOnly = true)]
    [Description("Lists the interests a member received and sent, with status, message and the other member's summary, plus today's sent count and daily limit.")]
    public Task<InterestInboxResponse> ListInboxAsync(
        [Description("The member's user id.")] Guid memberUserId,
        CancellationToken cancellationToken) =>
        interests.ListInboxAsync(memberUserId, cancellationToken);

    [McpServerTool(Name = "interest_expire_due", Destructive = false)]
    [Description("Expires every interest still unanswered after its expiry date, as the daily job does. Returns how many expired.")]
    public Task<int> ExpireDueAsync(CancellationToken cancellationToken) =>
        interests.ExpireDueAsync(cancellationToken);

    [McpServerTool(Name = "interest_read_settings", ReadOnly = true)]
    [Description("Reads the interest expiry days, cooling-off days after a decline and the daily interest limits for free and paid members.")]
    public Task<EngagementSettingsResponse> ReadSettingsAsync(CancellationToken cancellationToken) =>
        settings.ReadAsync(cancellationToken);

    [McpServerTool(Name = "interest_calculate_statistics", ReadOnly = true)]
    [Description("Counts all interests, open ones (sent or accepted) and closed ones.")]
    public Task<InterestRequestStatisticsResponse> CalculateStatisticsAsync(CancellationToken cancellationToken) =>
        interests.CalculateStatisticsAsync(cancellationToken);
}
