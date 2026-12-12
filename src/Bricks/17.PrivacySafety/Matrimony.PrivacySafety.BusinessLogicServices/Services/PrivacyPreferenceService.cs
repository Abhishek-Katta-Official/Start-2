using Matrimony.PrivacySafety.BusinessLogicServices.Helpers;
using Matrimony.PrivacySafety.BusinessLogicServices.Interfaces;
using Matrimony.PrivacySafety.BusinessLogicServices.Mappers;
using Matrimony.PrivacySafety.Domain.Entities;
using Matrimony.PrivacySafety.Domain.Repositories;
using Matrimony.PrivacySafety.DTOs.Requests;
using Matrimony.PrivacySafety.DTOs.Responses;

namespace Matrimony.PrivacySafety.BusinessLogicServices.Services;

public sealed class PrivacyPreferenceService(IPrivacyPreferenceRepository preferences, PrivacyPreferenceChanger changer, PrivacySafetyCommitter committer, TimeProvider timeProvider) : IPrivacyPreferenceService
{
    public async Task<PrivacyPreferenceResponse> ReadAsync(Guid userId, CancellationToken cancellationToken) =>
        (await preferences.FindAsync(userId, cancellationToken) ?? PrivacyPreference.CreateDefault(userId, timeProvider.GetUtcNow())).MapToResponse();

    public async Task<PrivacyPreferenceResponse> UpdateAsync(Guid userId, UpdatePrivacyPreferencesRequest request, CancellationToken cancellationToken)
    {
        var preference = await changer.ChangeAsync(userId, request, cancellationToken);
        await committer.CommitAsync(cancellationToken);
        return preference.MapToResponse();
    }
}
