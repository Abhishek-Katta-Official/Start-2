using System.ComponentModel;
using Matrimony.Profile.BusinessLogicServices.Interfaces;
using Matrimony.Profile.DTOs.Requests;
using Matrimony.Profile.DTOs.Responses;
using ModelContextProtocol.Server;

namespace Matrimony.Profile.Mcp.Tools;

[McpServerToolType]
public sealed class ProfileTools(IMemberProfileService service, IProfileLifecycleService lifecycle, IProfileVersionService versions, IProfileConfigurationService configuration)
{
    [McpServerTool(Name = "profile_list", ReadOnly = true)]
    [Description("Lists every member profile as a summary card with profile number, status, completion and quality score.")]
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
        lifecycle.ListReviewQueueAsync(cancellationToken);

    [McpServerTool(Name = "profile_search", ReadOnly = true)]
    [Description("Searches profiles in every status except archived with staff filters such as gender, age range, religion and city.")]
    public Task<ProfileSearchResponse> SearchAsync(ProfileSearchRequest request, CancellationToken cancellationToken) =>
        service.SearchAsStaffAsync(request, cancellationToken);

    [McpServerTool(Name = "profile_calculate_statistics", ReadOnly = true)]
    [Description("Calculates total, published and suspended or archived profile counts.")]
    public Task<MemberProfileStatisticsResponse> CalculateStatisticsAsync(CancellationToken cancellationToken) =>
        service.CalculateStatisticsAsync(cancellationToken);

    [McpServerTool(Name = "profile_list_versions", ReadOnly = true)]
    [Description("Lists the version history of a member's profile: who changed which section and when, and which version is published.")]
    public Task<IReadOnlyList<ProfileVersionResponse>> ListVersionsAsync(
        [Description("The member's user id.")] Guid memberUserId,
        CancellationToken cancellationToken) =>
        versions.ListAsync(memberUserId, cancellationToken);

    [McpServerTool(Name = "profile_list_effective_fields", ReadOnly = true)]
    [Description("Lists the effective profile field configuration (labels, visibility, required, public and validation limits) for a bureau and branch.")]
    public Task<IReadOnlyList<ProfileFieldResponse>> ListEffectiveFieldsAsync(
        [Description("The bureau (tenant) id, or empty for the platform defaults.")] Guid? tenantId,
        [Description("The branch id, or empty.")] Guid? branchId,
        CancellationToken cancellationToken) =>
        configuration.ListEffectiveAsync(tenantId, branchId, cancellationToken);
}
