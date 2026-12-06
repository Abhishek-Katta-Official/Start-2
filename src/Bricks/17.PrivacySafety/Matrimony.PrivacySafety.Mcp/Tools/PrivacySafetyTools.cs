using System.ComponentModel;
using Matrimony.PrivacySafety.BusinessLogicServices.Interfaces;
using Matrimony.PrivacySafety.DTOs.Responses;
using ModelContextProtocol.Server;

namespace Matrimony.PrivacySafety.Mcp.Tools;

[McpServerToolType]
public sealed class PrivacySafetyTools(IConsentService consents, IModerationService moderation, IRestrictionService restrictions, IPrivacyOversightService oversight)
{
    [McpServerTool(Name = "privacy_safety_list_consent_purposes", ReadOnly = true)]
    [Description("Lists the consent purposes in effect with their current wording, allowed channels and whether they are required.")]
    public Task<IReadOnlyList<ConsentPurposeResponse>> ListConsentPurposesAsync(CancellationToken cancellationToken) =>
        consents.ListPurposesAsync(cancellationToken);

    [McpServerTool(Name = "privacy_safety_list_moderation_queue", ReadOnly = true)]
    [Description("Lists moderation cases, most severe first. Without a status it lists open, investigating and appealed cases. Notes and evidence are not included.")]
    public Task<IReadOnlyList<ModerationCaseResponse>> ListModerationQueueAsync(
        [Description("Optional case status: Open, Investigating, Actioned, Dismissed, UnderAppeal or Closed.")] string? status,
        CancellationToken cancellationToken) =>
        moderation.ListQueueAsync(status, cancellationToken);

    [McpServerTool(Name = "privacy_safety_list_restrictions", ReadOnly = true)]
    [Description("Lists every safety restriction issued for a user, with status, dates and appeal state.")]
    public Task<IReadOnlyList<SafetyRestrictionResponse>> ListRestrictionsAsync(
        [Description("The restricted user's id.")] Guid subjectUserId,
        CancellationToken cancellationToken) =>
        restrictions.ListForSubjectAsync(subjectUserId, cancellationToken);

    [McpServerTool(Name = "privacy_safety_decide", ReadOnly = true)]
    [Description("Asks the privacy policy whether one user may perform an action on another (profile.view, search.discover, interest.send, chat.send). Returns Allow, Deny or RequiresReview with a safe reason code.")]
    public Task<PrivacyDecisionResponse> DecideAsync(
        [Description("The user who wants to act.")] Guid actorUserId,
        [Description("The user the action is about.")] Guid subjectUserId,
        [Description("The action code, for example profile.view.")] string action,
        CancellationToken cancellationToken) =>
        oversight.DecideAsync(actorUserId, subjectUserId, action, cancellationToken);

    [McpServerTool(Name = "privacy_safety_calculate_statistics", ReadOnly = true)]
    [Description("Counts open moderation cases, restrictions in force, restrictions waiting for approval, open data-subject requests and active blocks.")]
    public Task<PrivacySafetyStatisticsResponse> CalculateStatisticsAsync(CancellationToken cancellationToken) =>
        oversight.CalculateStatisticsAsync(cancellationToken);
}
