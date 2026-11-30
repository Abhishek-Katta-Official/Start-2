using System.ComponentModel;
using Matrimony.Profile.BusinessLogicServices.Interfaces;
using Matrimony.Profile.DTOs.Responses;
using ModelContextProtocol.Server;

namespace Matrimony.Profile.Mcp.Tools;

[McpServerToolType]
public sealed class ProfileTools(IMemberProfileService service)
{
    [McpServerTool(Name = "profile_list", ReadOnly = true)]
    [Description("Lists every member profile record in the Profile brick.")]
    public Task<IReadOnlyList<MemberProfileResponse>> ListAsync(CancellationToken cancellationToken) =>
        service.ListAsync(cancellationToken);

    [McpServerTool(Name = "profile_find", ReadOnly = true)]
    [Description("Finds one member profile record by its id.")]
    public Task<MemberProfileResponse?> FindAsync(
        [Description("The member profile id.")] Guid id,
        CancellationToken cancellationToken) =>
        service.FindAsync(id, cancellationToken);

    [McpServerTool(Name = "profile_create", Destructive = false)]
    [Description("Creates a new member profile record in the Pending status.")]
    public Task<MemberProfileResponse> CreateAsync(CancellationToken cancellationToken) =>
        service.CreateAsync(cancellationToken);

    [McpServerTool(Name = "profile_calculate_statistics", ReadOnly = true)]
    [Description("Calculates total, active and archived member profile counts.")]
    public Task<MemberProfileStatisticsResponse> CalculateStatisticsAsync(CancellationToken cancellationToken) =>
        service.CalculateStatisticsAsync(cancellationToken);
}
