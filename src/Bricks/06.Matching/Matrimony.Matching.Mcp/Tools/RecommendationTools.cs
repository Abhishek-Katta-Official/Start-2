using System.ComponentModel;
using Matrimony.Matching.BusinessLogicServices.Interfaces;
using Matrimony.Matching.DTOs.Responses;
using ModelContextProtocol.Server;

namespace Matrimony.Matching.Mcp.Tools;

[McpServerToolType]
public sealed class RecommendationTools(
    IMatchRecommendationService recommendations,
    IMatchRecalculationService recalculation,
    IMatchScoringSettingsService settings)
{
    [McpServerTool(Name = "matching_list_recommendations", ReadOnly = true)]
    [Description("Lists today's match recommendations for a member, with score, source and matched and missed criteria. Recalculates first when the member's profile, preferences or the scoring weights changed.")]
    public Task<IReadOnlyList<MatchRecommendationResponse>> ListRecommendationsAsync(
        [Description("The member's user id.")] Guid memberUserId,
        CancellationToken cancellationToken) =>
        recommendations.ListTodayAsync(memberUserId, cancellationToken);

    [McpServerTool(Name = "matching_recalculate", Destructive = false)]
    [Description("Recalculates today's recommendations for every published member, as the nightly job does.")]
    public Task<MatchRecalculationResponse> RecalculateAsync(CancellationToken cancellationToken) =>
        recalculation.RecalculateAllAsync(cancellationToken);

    [McpServerTool(Name = "matching_read_weights", ReadOnly = true)]
    [Description("Reads the scoring weights per dimension, whether horoscope matching is enabled and the daily recommendation limit.")]
    public Task<MatchScoringSettingsResponse> ReadWeightsAsync(CancellationToken cancellationToken) =>
        settings.ReadAsync(cancellationToken);
}
