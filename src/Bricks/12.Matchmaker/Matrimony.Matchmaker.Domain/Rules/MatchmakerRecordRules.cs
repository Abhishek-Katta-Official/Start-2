using Matrimony.Matchmaker.Domain.Enums;
using Matrimony.Matchmaker.Domain.Values;
using Matrimony.SharedKernel.Extensions;

namespace Matrimony.Matchmaker.Domain.Rules;

public static class MatchmakerRecordRules
{
    public const int MaximumNameLength = 100;
    public const int MaximumLanguagesLength = 200;
    public const int MaximumYears = 60;

    private static readonly IReadOnlyDictionary<(MatchmakerStaffStatus From, MatchmakerAction Action), MatchmakerStaffStatus> Transitions = new Dictionary<(MatchmakerStaffStatus, MatchmakerAction), MatchmakerStaffStatus>
    {
        [(MatchmakerStaffStatus.Active, MatchmakerAction.Pause)] = MatchmakerStaffStatus.Paused,
        [(MatchmakerStaffStatus.Paused, MatchmakerAction.Resume)] = MatchmakerStaffStatus.Active,
        [(MatchmakerStaffStatus.Pending, MatchmakerAction.Resume)] = MatchmakerStaffStatus.Active,
        [(MatchmakerStaffStatus.Active, MatchmakerAction.Archive)] = MatchmakerStaffStatus.Archived,
        [(MatchmakerStaffStatus.Paused, MatchmakerAction.Archive)] = MatchmakerStaffStatus.Archived,
        [(MatchmakerStaffStatus.Pending, MatchmakerAction.Archive)] = MatchmakerStaffStatus.Archived,
    };

    public static MatchmakerStaffStatus Resolve(MatchmakerStaffStatus from, MatchmakerAction action) =>
        Transitions.TryGetValue((from, action), out var status) ? status : throw MatchmakerErrors.Conflict("This matchmaker's status has changed. Reload and try again.");

    public static IReadOnlyList<MatchmakerAction> ListActions(MatchmakerStaffStatus status) =>
        Transitions.Keys.Where(key => key.From == status).Select(key => key.Action).ToList();

    public static MatchmakerDetails Require(string? displayName, string? languages, int yearsOfExperience) =>
        new(RequireName(displayName), RequireLanguages(languages), RequireYears(yearsOfExperience));

    public static string DescribeActivity(MatchmakerAction action) => action switch
    {
        MatchmakerAction.Pause => MatchmakerActivityActions.RecordPaused,
        MatchmakerAction.Resume => MatchmakerActivityActions.RecordResumed,
        _ => MatchmakerActivityActions.RecordArchived
    };

    private static string RequireName(string? name) =>
        name.TrimToNull() is { Length: >= 2 and <= MaximumNameLength } value ? value : throw MatchmakerErrors.Invalid("name_invalid", $"Write the name members see, in 2 to {MaximumNameLength} characters.");

    private static string RequireLanguages(string? languages) =>
        languages.TrimToNull() is { Length: <= MaximumLanguagesLength } value ? value : throw MatchmakerErrors.Invalid("languages_invalid", $"Write the languages this matchmaker speaks, in up to {MaximumLanguagesLength} characters.");

    private static int RequireYears(int years) =>
        years is >= 0 and <= MaximumYears ? years : throw MatchmakerErrors.Invalid("years_invalid", $"Set the years of experience between 0 and {MaximumYears}.");
}
