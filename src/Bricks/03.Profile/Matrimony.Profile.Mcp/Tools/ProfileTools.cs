using System.ComponentModel;
using Matrimony.Profile.BusinessLogicServices.Interfaces;
using Matrimony.Profile.DTOs.Requests;
using Matrimony.Profile.DTOs.Responses;
using ModelContextProtocol.Server;

namespace Matrimony.Profile.Mcp.Tools;

[McpServerToolType]
public sealed class ProfileTools(IMemberProfileService service)
{
    [McpServerTool(Name = "profile_list", ReadOnly = true)]
    [Description("Lists every member profile as a summary card with status and completion.")]
    public Task<IReadOnlyList<ProfileCardResponse>> ListAsync(CancellationToken cancellationToken) =>
        service.ListAsync(cancellationToken);

    [McpServerTool(Name = "profile_find", ReadOnly = true)]
    [Description("Finds one member profile card by its id, in any status.")]
    public Task<ProfileCardResponse?> FindAsync(
        [Description("The profile id.")] Guid id,
        CancellationToken cancellationToken) =>
        service.FindCardAsync(id, includeUnpublished: true, cancellationToken);

    [McpServerTool(Name = "profile_review_queue", ReadOnly = true)]
    [Description("Lists profiles submitted and waiting for verification.")]
    public Task<IReadOnlyList<ProfileCardResponse>> ListReviewQueueAsync(CancellationToken cancellationToken) =>
        service.ListReviewQueueAsync(cancellationToken);

    [McpServerTool(Name = "profile_search", ReadOnly = true)]
    [Description("Searches profiles in every status with staff filters such as gender, age range, religion and city.")]
    public Task<ProfileSearchResponse> SearchAsync(ProfileSearchRequest request, CancellationToken cancellationToken) =>
        service.SearchAsStaffAsync(request, cancellationToken);

    [McpServerTool(Name = "profile_calculate_statistics", ReadOnly = true)]
    [Description("Calculates total, published and suspended profile counts.")]
    public Task<MemberProfileStatisticsResponse> CalculateStatisticsAsync(CancellationToken cancellationToken) =>
        service.CalculateStatisticsAsync(cancellationToken);
}
