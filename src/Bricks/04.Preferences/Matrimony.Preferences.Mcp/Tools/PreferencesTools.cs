using System.ComponentModel;
using Matrimony.Preferences.BusinessLogicServices.Interfaces;
using Matrimony.Preferences.DTOs.Responses;
using ModelContextProtocol.Server;

namespace Matrimony.Preferences.Mcp.Tools;

[McpServerToolType]
public sealed class PreferencesTools(IPartnerPreferenceService service, IPreferenceConfigurationService configuration)
{
    [McpServerTool(Name = "preferences_list", ReadOnly = true)]
    [Description("Lists every member's preference set with status, version and completion.")]
    public Task<IReadOnlyList<PreferenceSetSummaryResponse>> ListAsync(CancellationToken cancellationToken) =>
        service.ListAsync(null, cancellationToken);

    [McpServerTool(Name = "preferences_find_for_user", ReadOnly = true)]
    [Description("Finds the preference set of one user, with draft and published criteria.")]
    public Task<PreferenceSetResponse?> FindForUserAsync(
        [Description("The user id.")] Guid userId,
        CancellationToken cancellationToken) =>
        service.FindMineAsync(userId, cancellationToken);

    [McpServerTool(Name = "preferences_list_effective_fields", ReadOnly = true)]
    [Description("Lists the effective preference fields for a bureau and branch.")]
    public Task<PreferenceConfigurationResponse> ListEffectiveFieldsAsync(
        [Description("The bureau (tenant) id, if any.")] Guid? tenantId,
        [Description("The branch id, if any.")] Guid? branchId,
        CancellationToken cancellationToken) =>
        configuration.ReadEffectiveAsync(tenantId, branchId, cancellationToken);

    [McpServerTool(Name = "preferences_calculate_statistics", ReadOnly = true)]
    [Description("Counts preference sets by status and their average completion.")]
    public Task<PartnerPreferenceStatisticsResponse> CalculateStatisticsAsync(CancellationToken cancellationToken) =>
        service.CalculateStatisticsAsync(cancellationToken);
}
