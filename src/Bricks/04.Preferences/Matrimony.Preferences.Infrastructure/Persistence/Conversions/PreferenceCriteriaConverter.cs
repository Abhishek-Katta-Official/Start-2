using Matrimony.Preferences.Domain.Values;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Matrimony.Preferences.Infrastructure.Persistence.Conversions;

public sealed class PreferenceCriteriaConverter() : ValueConverter<List<PreferenceCriterion>, string>(
    criteria => PreferenceJson.Write(criteria),
    json => PreferenceJson.Read(json));
