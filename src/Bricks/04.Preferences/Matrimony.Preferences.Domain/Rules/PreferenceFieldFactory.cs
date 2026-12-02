using Matrimony.Preferences.Domain.Enums;
using Matrimony.Preferences.Domain.Values;

namespace Matrimony.Preferences.Domain.Rules;

public static class PreferenceFieldFactory
{
    public static PreferenceFieldDefinition Range(string code, PreferenceSectionCode section, string label, int order, decimal minimum, decimal maximum, string help) =>
        new(code, section, label, PreferenceDataType.Integer, order) { MinValue = minimum, MaxValue = maximum, HelpText = help, UnknownPolicy = UnknownDataPolicy.Fail };

    public static PreferenceFieldDefinition Amount(string code, PreferenceSectionCode section, string label, int order, decimal maximum, string help) =>
        new(code, section, label, PreferenceDataType.Decimal, order) { MinValue = 0, MaxValue = maximum, HelpText = help };

    public static PreferenceFieldDefinition Choice(string code, PreferenceSectionCode section, string label, int order, IReadOnlyList<string> options, string help) =>
        new(code, section, label, PreferenceDataType.MultiLookup, order) { Options = options, HelpText = help };

    public static PreferenceFieldDefinition Single(string code, PreferenceSectionCode section, string label, int order, IReadOnlyList<string> options, string help) =>
        new(code, section, label, PreferenceDataType.Lookup, order) { Options = options, HelpText = help };

    public static PreferenceFieldDefinition Codes(string code, PreferenceSectionCode section, string label, int order, IReadOnlyList<string> suggestions, string help) =>
        new(code, section, label, PreferenceDataType.MultiLookup, order) { Suggestions = suggestions, HelpText = help };

    public static PreferenceFieldDefinition Flag(string code, PreferenceSectionCode section, string label, int order, string help) =>
        new(code, section, label, PreferenceDataType.Boolean, order) { Options = ["true", "false"], HelpText = help, DefaultWeight = 5 };

    public static PreferenceFieldDefinition Note(string code, PreferenceSectionCode section, string label, int order, string help) =>
        new(code, section, label, PreferenceDataType.Text, order) { HelpText = help, DefaultMode = PreferenceMatchMode.Informational, DefaultWeight = null, IsSearchable = false, IsScorable = false, UnknownPolicy = UnknownDataPolicy.Ignore };
}
