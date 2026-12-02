using Matrimony.Preferences.Domain.Values;

namespace Matrimony.Preferences.BusinessLogicServices.Helpers;

public sealed record PreferenceCriteriaUpdate(IReadOnlyList<PreferenceCriterion> Criteria, int CompletionPercent, int CompletionBefore, IReadOnlyList<PreferenceCriterionChange> Changes);
