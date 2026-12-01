using Matrimony.SharedKernel.Matching;

namespace Matrimony.Matching.Domain.Scoring;

public sealed record MatchParty(MatchProfileSnapshot Profile, MatchPreferenceSnapshot Preference)
{
    public Guid UserId => Profile.UserId;
}
