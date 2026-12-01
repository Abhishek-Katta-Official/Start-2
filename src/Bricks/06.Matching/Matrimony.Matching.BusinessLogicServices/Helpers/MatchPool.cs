using Matrimony.Matching.Domain.Entities;
using Matrimony.Matching.Domain.Rules;
using Matrimony.Matching.Domain.Scoring;
using Matrimony.SharedKernel.Matching;

namespace Matrimony.Matching.BusinessLogicServices.Helpers;

public sealed record MatchPool(
    IReadOnlyList<MatchProfileSnapshot> Profiles,
    IReadOnlyDictionary<Guid, MatchPreferenceSnapshot> Preferences,
    MatchScoringSettings Settings)
{
    public MatchParty PartyOf(MatchProfileSnapshot profile) =>
        new(profile, Preferences.GetValueOrDefault(profile.UserId) ?? MatchPreferenceSnapshot.Open(profile.UserId));

    public MatchParty? FindParty(Guid userId) =>
        Profiles.FirstOrDefault(profile => profile.UserId == userId) is { } profile ? PartyOf(profile) : null;

    public MatchEvaluation Evaluate(MatchParty member, MatchParty candidate) =>
        CompatibilityScorer.Evaluate(member, candidate, Settings.Weights, Settings.IsHoroscopeEnabled);
}
