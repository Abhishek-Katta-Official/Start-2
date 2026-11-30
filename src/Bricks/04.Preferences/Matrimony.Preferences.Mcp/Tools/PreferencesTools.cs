using System.ComponentModel;
using Matrimony.Preferences.BusinessLogicServices.Interfaces;
using Matrimony.Preferences.DTOs.Responses;
using ModelContextProtocol.Server;

namespace Matrimony.Preferences.Mcp.Tools;

[McpServerToolType]
public sealed class PreferencesTools(IPartnerPreferenceService service)
{
    [McpServerTool(Name = "preferences_list", ReadOnly = true)]
    [Description("Lists every partner preference record in the Preferences brick.")]
    public Task<IReadOnlyList<PartnerPreferenceResponse>> ListAsync(CancellationToken cancellationToken) =>
        service.ListAsync(cancellationToken);

    [McpServerTool(Name = "preferences_find", ReadOnly = true)]
    [Description("Finds one partner preference record by its id.")]
    public Task<PartnerPreferenceResponse?> FindAsync(
        [Description("The partner preference id.")] Guid id,
        CancellationToken cancellationToken) =>
        service.FindAsync(id, cancellationToken);

    [McpServerTool(Name = "preferences_create", Destructive = false)]
    [Description("Creates a new partner preference record in the Pending status.")]
    public Task<PartnerPreferenceResponse> CreateAsync(CancellationToken cancellationToken) =>
        service.CreateAsync(cancellationToken);

    [McpServerTool(Name = "preferences_calculate_statistics", ReadOnly = true)]
    [Description("Calculates total, active and archived partner preference counts.")]
    public Task<PartnerPreferenceStatisticsResponse> CalculateStatisticsAsync(CancellationToken cancellationToken) =>
        service.CalculateStatisticsAsync(cancellationToken);
}
