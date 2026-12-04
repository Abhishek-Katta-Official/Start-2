using System.ComponentModel;
using Matrimony.Interest.BusinessLogicServices.Interfaces;
using Matrimony.Interest.Domain.Values;
using Matrimony.Interest.DTOs.Responses;
using ModelContextProtocol.Server;

namespace Matrimony.Interest.Mcp.Tools;

[McpServerToolType]
public sealed class InterestTools(IInterestService interests, IInterestConnectionService connections, IInterestPolicyService policies, IInterestModerationService moderation, IInterestMaintenanceService maintenance)
{
    [McpServerTool(Name = "interest_list_inbox", ReadOnly = true)]
    [Description("Lists the interests a member received and sent with status and allowed actions, their mutual-interest connections, and today's sent count and daily limit.")]
    public Task<InterestInboxResponse> ListInboxAsync(
        [Description("The member's user id.")] Guid memberUserId,
        CancellationToken cancellationToken) =>
        interests.ListInboxAsync(InterestActor.Self(memberUserId), cancellationToken);

    [McpServerTool(Name = "interest_find", ReadOnly = true)]
    [Description("Reads one interest as the given member sees it: status, messages, status timeline, connection and next actions.")]
    public Task<InterestDetailResponse> FindAsync(
        [Description("The member's user id (sender or recipient).")] Guid memberUserId,
        [Description("The interest id.")] Guid interestId,
        CancellationToken cancellationToken) =>
        interests.FindAsync(InterestActor.Self(memberUserId), interestId, cancellationToken);

    [McpServerTool(Name = "interest_list_connections", ReadOnly = true)]
    [Description("Lists a member's mutual-interest connections (active, closed or blocked).")]
    public Task<IReadOnlyList<InterestConnectionResponse>> ListConnectionsAsync(
        [Description("The member's user id.")] Guid memberUserId,
        CancellationToken cancellationToken) =>
        connections.ListAsync(InterestActor.Self(memberUserId), cancellationToken);

    [McpServerTool(Name = "interest_read_effective_policy", ReadOnly = true)]
    [Description("Reads the interest policy that applies to a member after Platform, Tenant and Branch policies are combined.")]
    public Task<EffectiveInterestPolicyResponse> ReadEffectivePolicyAsync(
        [Description("The member's user id.")] Guid memberUserId,
        CancellationToken cancellationToken) =>
        policies.ReadEffectiveAsync(memberUserId, cancellationToken);

    [McpServerTool(Name = "interest_list_policies", ReadOnly = true)]
    [Description("Lists interest policy versions, optionally for one scope (Platform, Tenant or Branch) and scope id.")]
    public Task<IReadOnlyList<InterestPolicyResponse>> ListPoliciesAsync(
        [Description("Platform, Tenant or Branch; empty for all.")] string? scope,
        [Description("The tenant or branch id; empty for all.")] Guid? scopeId,
        CancellationToken cancellationToken) =>
        policies.ListAsync(scope, scopeId, cancellationToken);

    [McpServerTool(Name = "interest_calculate_statistics", ReadOnly = true)]
    [Description("Counts interests by status, open ones, closed ones and open mutual-interest connections.")]
    public Task<InterestRequestStatisticsResponse> CalculateStatisticsAsync(CancellationToken cancellationToken) =>
        moderation.CalculateStatisticsAsync(cancellationToken);

    [McpServerTool(Name = "interest_expire_due", Destructive = false)]
    [Description("Expires every interest still unanswered after its expiry date, as the daily job does. Returns how many expired.")]
    public Task<int> ExpireDueAsync(CancellationToken cancellationToken) =>
        maintenance.ExpireDueAsync(cancellationToken);
}
