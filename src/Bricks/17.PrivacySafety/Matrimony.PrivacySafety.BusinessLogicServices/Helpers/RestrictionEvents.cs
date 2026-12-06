using Matrimony.PrivacySafety.Domain.Entities;
using Matrimony.PrivacySafety.Domain.Enums;
using Matrimony.SharedKernel.Safety;

namespace Matrimony.PrivacySafety.BusinessLogicServices.Helpers;

public sealed class RestrictionEvents(PrivacySafetyRecorder recorder)
{
    public void RaiseAppliedIfInForce(SafetyRestriction restriction)
    {
        if (restriction.Status == RestrictionStatus.Active) recorder.Raise(PrivacySafetyEventTypes.SafetyRestrictionApplied, restriction.SubjectUserId, null, restriction.RestrictionType.ToString());
    }

    public void RaiseRemoved(SafetyRestriction restriction) =>
        recorder.Raise(PrivacySafetyEventTypes.SafetyRestrictionRemoved, restriction.SubjectUserId, null, restriction.RestrictionType.ToString());
}
