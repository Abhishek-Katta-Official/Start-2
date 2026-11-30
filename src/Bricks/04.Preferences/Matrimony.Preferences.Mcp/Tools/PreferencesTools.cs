using System.ComponentModel;
using Matrimony.Preferences.BusinessLogicServices.Interfaces;
using Matrimony.Preferences.DTOs.Responses;
using ModelContextProtocol.Server;

namespace Matrimony.Preferences.Mcp.Tools;

[McpServerToolType]
public sealed class PreferencesTools(IPartnerPreferenceService service)
{
    [McpServerTool(Name = "preferences_list", ReadOnly = true)]
    [Description("Lists every member's partner preferences.")]
    public Task<IReadOnlyList<PartnerPreferenceResponse>> ListAsync(CancellationToken cancellationToken) =>
        service.ListAsync(cancellationToken);

    [McpServerTool(Name = "preferences_find_for_user", ReadOnly = true)]
    [Description("Finds the partner preferences of one user.")]
    public Task<PartnerPreferenceResponse?> FindForUserAsync(
        [Description("The user id.")] Guid userId,
        CancellationToken cancellationToken) =>
        service.FindMineAsync(userId, cancellationToken);

    [McpServerTool(Name = "preferences_calculate_statistics", ReadOnly = true)]
    [Description("Counts members who have set partner preferences.")]
    public Task<PartnerPreferenceStatisticsResponse> CalculateStatisticsAsync(CancellationToken cancellationToken) =>
        service.CalculateStatisticsAsync(cancellationToken);
}
