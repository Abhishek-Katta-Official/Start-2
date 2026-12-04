using Matrimony.Interest.BusinessLogicServices.Helpers;
using Matrimony.Interest.BusinessLogicServices.Interfaces;
using Matrimony.Interest.BusinessLogicServices.Mappers;
using Matrimony.Interest.Domain.Entities;
using Matrimony.Interest.Domain.Enums;
using Matrimony.Interest.Domain.Repositories;
using Matrimony.Interest.Domain.Rules;
using Matrimony.Interest.Domain.Values;
using Matrimony.Interest.DTOs.Requests;
using Matrimony.Interest.DTOs.Responses;

namespace Matrimony.Interest.BusinessLogicServices.Services;

public sealed class EngagementSettingsService(IInterestPolicyRepository policies, InterestPolicyPublisher publisher) : IEngagementSettingsService
{
    public const string Notes = "Saved from the Engagement settings screen.";

    public async Task<EngagementSettingsResponse> ReadAsync(CancellationToken cancellationToken) =>
        await policies.FindPublishedAsync(InterestPolicyScope.Platform, null, cancellationToken) is { } policy
            ? policy.Settings.MapToEngagementSettings(policy.EffectiveFrom)
            : InterestPolicySettings.Default.MapToEngagementSettings(null);

    public async Task<EngagementSettingsResponse> UpdateAsync(Guid userId, EngagementSettingsRequest request, CancellationToken cancellationToken)
    {
        var current = (await policies.FindPublishedAsync(InterestPolicyScope.Platform, null, cancellationToken))?.Settings ?? InterestPolicySettings.Default;
        var version = await policies.NextVersionAsync(InterestPolicyScope.Platform, null, cancellationToken);
        var policy = policies.Add(InterestPolicy.CreateDraft(InterestPolicyScope.Platform, null, version, InterestPolicyRules.EnsureValid(request.MapToSettings(current)), Notes));
        await publisher.PublishAsync(userId, policy, cancellationToken);
        return policy.Settings.MapToEngagementSettings(policy.EffectiveFrom);
    }
}
