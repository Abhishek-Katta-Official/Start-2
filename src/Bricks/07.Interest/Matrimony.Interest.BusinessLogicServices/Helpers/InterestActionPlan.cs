namespace Matrimony.Interest.BusinessLogicServices.Helpers;

public sealed record InterestActionPlan(string Action, string StaffPermission, string EventType, Func<InterestActionContext, CancellationToken, Task> Apply)
{
    public static InterestActionPlan Of(string action, string staffPermission, string eventType, Action<InterestActionContext> apply) =>
        new(action, staffPermission, eventType, (context, _) =>
        {
            apply(context);
            return Task.CompletedTask;
        });
}
