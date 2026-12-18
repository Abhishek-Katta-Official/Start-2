using Matrimony.SharedKernel;

namespace Matrimony.Notification.Domain.Rules;

public static class TemplateVariableRules
{
    public static void EnsureKnown(IReadOnlyCollection<string> allowedVariables, params IEnumerable<string>[] usedNames)
    {
        var unknown = usedNames.SelectMany(names => names).Where(name => !allowedVariables.Contains(name, StringComparer.Ordinal)).Distinct().ToList();
        if (unknown.Count > 0) throw new BusinessRuleException(NotificationOutcomeCodes.UnknownVariable, "The notification uses a variable its template does not allow.", unknown);
    }
}
