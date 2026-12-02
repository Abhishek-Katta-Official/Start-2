using Matrimony.Profile.Domain.Entities;
using Matrimony.Profile.Domain.Rules;
using Matrimony.Profile.Domain.Values;
using Matrimony.SharedKernel.Profiles;

namespace Matrimony.Profile.BusinessLogicServices.Helpers;

public sealed class ProfileMetricsRefresher(ProfileEventWriter events)
{
    public ProfileCompletionResult Refresh(MemberProfile profile, IReadOnlyList<EffectiveProfileField> fields)
    {
        var completion = ProfileCompletion.Calculate(profile, fields);
        var previousPercent = profile.CompletionPercent;
        profile.RecordMetrics(completion.Percent, ProfileQuality.Calculate(profile, completion));
        if (previousPercent != completion.Percent) events.Write(ProfileEventTypes.ProfileCompletionChanged, profile, new { PreviousPercent = previousPercent, completion.Percent });
        return completion;
    }
}
