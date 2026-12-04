using Matrimony.Preferences.BusinessLogicServices.Helpers;
using Matrimony.Preferences.Domain.Criteria;
using Matrimony.Preferences.Domain.Entities;
using Matrimony.Preferences.Domain.Enums;
using Matrimony.Preferences.Domain.Repositories;
using Matrimony.Preferences.Domain.Rules;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Preferences.BusinessLogicServices.Services;

public sealed class PreferenceLegacyImporter(IPartnerPreferenceRepository repository, IPreferenceUnitOfWork unitOfWork, PreferenceEligibilityGuard eligibility, PreferenceVersionPublisher publisher, PreferenceCommitter committer)
{
    public const string JobName = "preferences.legacy-import";

    public const int BatchSize = 200;

    public static Task ImportPendingAsync(IServiceProvider services, CancellationToken cancellationToken) =>
        services.GetRequiredService<PreferenceLegacyImporter>().ImportAsync(cancellationToken);

    public async Task<int> ImportAsync(CancellationToken cancellationToken)
    {
        var legacy = await repository.ListLegacyAsync(BatchSize, cancellationToken);
        foreach (var preference in legacy)
        {
            await ImportAsync(preference, cancellationToken);
        }
        await committer.CommitAsync(cancellationToken);
        return legacy.Count;
    }

    private async Task ImportAsync(PartnerPreference preference, CancellationToken cancellationToken)
    {
        var criteria = PreferenceCriteriaEditor.NormalizeAll(LegacyCriteriaConversion.Merge([], PreferenceJsonText.Read<PartnerCriteria>(preference.LegacyCriteria) ?? PartnerCriteria.Empty));
        preference.AttachProfile(await eligibility.FindProfileIdAsync(preference.OwnerUserId, cancellationToken));
        preference.CompleteImport(await unitOfWork.NextPreferenceNumberAsync(cancellationToken));
        preference.ReplaceCriteria(criteria, PreferenceCompletion.Calculate(criteria, PreferenceFieldConfigurationRules.Resolve([])));
        await publisher.PublishAsync(preference, criteria, new PreferencePublication(PreferenceExpiryRunner.SystemActor, "Imported from the earlier preference form", null, PreferenceChangeType.Import), cancellationToken);
    }
}
