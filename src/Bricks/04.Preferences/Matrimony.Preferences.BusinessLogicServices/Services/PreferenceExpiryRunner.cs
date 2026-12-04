using Matrimony.Preferences.BusinessLogicServices.Helpers;
using Matrimony.Preferences.Domain.Enums;
using Matrimony.Preferences.Domain.Repositories;
using Matrimony.Preferences.Domain.Values;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Preferences.BusinessLogicServices.Services;

public sealed class PreferenceExpiryRunner(IPartnerPreferenceRepository repository, PreferenceTransitions transitions, PreferenceCommitter committer, PreferenceClock clock)
{
    public const string JobName = "preferences.expiry";

    public static readonly PreferenceActor SystemActor = new(Guid.Empty, PreferenceChangeSource.System);

    public static Task ExpireDueAsync(IServiceProvider services, CancellationToken cancellationToken) =>
        services.GetRequiredService<PreferenceExpiryRunner>().ExpireAsync(cancellationToken);

    public async Task<int> ExpireAsync(CancellationToken cancellationToken)
    {
        var due = await repository.ListDueForExpiryAsync(clock.Now, cancellationToken);
        foreach (var preference in due)
        {
            transitions.Move(preference, PreferenceLifecycleAction.Expire, SystemActor, "The end date passed.");
        }
        await committer.CommitAsync(cancellationToken);
        return due.Count;
    }
}
