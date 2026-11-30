using System.ComponentModel;
using Matrimony.Matching.BusinessLogicServices.Interfaces;
using Matrimony.Matching.DTOs.Responses;
using ModelContextProtocol.Server;

namespace Matrimony.Matching.Mcp.Tools;

[McpServerToolType]
public sealed class MatchingTools(IMatchCandidateService service)
{
    [McpServerTool(Name = "matching_list", ReadOnly = true)]
    [Description("Lists every match candidate record in the Matching brick.")]
    public Task<IReadOnlyList<MatchCandidateResponse>> ListAsync(CancellationToken cancellationToken) =>
        service.ListAsync(cancellationToken);

    [McpServerTool(Name = "matching_find", ReadOnly = true)]
    [Description("Finds one match candidate record by its id.")]
    public Task<MatchCandidateResponse?> FindAsync(
        [Description("The match candidate id.")] Guid id,
        CancellationToken cancellationToken) =>
        service.FindAsync(id, cancellationToken);

    [McpServerTool(Name = "matching_create", Destructive = false)]
    [Description("Creates a new match candidate record in the Pending status.")]
    public Task<MatchCandidateResponse> CreateAsync(CancellationToken cancellationToken) =>
        service.CreateAsync(cancellationToken);

    [McpServerTool(Name = "matching_calculate_statistics", ReadOnly = true)]
    [Description("Calculates total, active and archived match candidate counts.")]
    public Task<MatchCandidateStatisticsResponse> CalculateStatisticsAsync(CancellationToken cancellationToken) =>
        service.CalculateStatisticsAsync(cancellationToken);
}
