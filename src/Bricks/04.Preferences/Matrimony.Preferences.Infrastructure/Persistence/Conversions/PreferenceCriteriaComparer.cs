using Matrimony.Preferences.Domain.Values;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace Matrimony.Preferences.Infrastructure.Persistence.Conversions;

public sealed class PreferenceCriteriaComparer() : ValueComparer<List<PreferenceCriterion>>(
    (first, second) => PreferenceJson.Write(first!) == PreferenceJson.Write(second!),
    criteria => PreferenceJson.Write(criteria).GetHashCode(),
    criteria => PreferenceJson.Read(PreferenceJson.Write(criteria)));
