using System.Globalization;
using Matrimony.PrivacySafety.BusinessLogicServices.Mappers;
using Matrimony.PrivacySafety.Domain.Entities;
using Matrimony.PrivacySafety.Domain.Repositories;
using Matrimony.PrivacySafety.Domain.Rules;
using Matrimony.PrivacySafety.DTOs.Requests;
using Matrimony.SharedKernel.Safety;

namespace Matrimony.PrivacySafety.BusinessLogicServices.Helpers;

public sealed class PrivacyPreferenceChanger(IPrivacyPreferenceRepository preferences, PrivacySafetyRecorder recorder, TimeProvider timeProvider)
{
    public const string AuditAction = "preferences.update";

    public async Task<PrivacyPreference> ChangeAsync(Guid userId, UpdatePrivacyPreferencesRequest request, CancellationToken cancellationToken)
    {
        var settings = request.MapToSettings();
        var preference = await preferences.FindAsync(userId, cancellationToken) ?? AddDefault(userId);
        PrivacyPreferenceRules.EnsureExpectedVersion(preference.Version, request.ExpectedVersion);
        preference.Apply(settings, timeProvider.GetUtcNow());
        Record(userId, preference);
        return preference;
    }

    private void Record(Guid userId, PrivacyPreference preference)
    {
        recorder.Audit(userId, userId, AuditAction, nameof(PrivacyPreference), preference.Id, $"Version {preference.Version}");
        recorder.Raise(PrivacySafetyEventTypes.PrivacyPreferencesChanged, userId, null, preference.Version.ToString(CultureInfo.InvariantCulture));
    }

    private PrivacyPreference AddDefault(Guid userId)
    {
        var preference = PrivacyPreference.CreateDefault(userId, timeProvider.GetUtcNow());
        preferences.Add(preference);
        return preference;
    }
}
