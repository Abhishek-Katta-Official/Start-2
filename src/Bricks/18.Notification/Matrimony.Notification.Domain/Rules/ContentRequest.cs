using System.Globalization;

namespace Matrimony.Notification.Domain.Rules;

public sealed record ContentRequest(string TemplateCode, IReadOnlyList<string> AllowedVariables, IReadOnlyDictionary<string, string> Variables)
{
    public const string GroupCountVariable = "groupCount";

    public static IReadOnlyList<string> GroupedVariables { get; } = [GroupCountVariable];

    public static ContentRequest ForOne(NotificationTypeDefinition definition, IReadOnlyDictionary<string, string> variables) =>
        new(definition.Code, definition.AllowedVariables, variables);

    public static ContentRequest ForGroup(NotificationTypeDefinition definition, int groupCount) =>
        new(definition.GroupedTemplateCode, GroupedVariables, new Dictionary<string, string> { [GroupCountVariable] = groupCount.ToString(CultureInfo.InvariantCulture) });
}
