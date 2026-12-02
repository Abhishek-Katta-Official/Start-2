namespace Matrimony.Preferences.Domain.Values;

public sealed record PreferenceEvaluation(int CompletionPercent, IReadOnlyList<PreferenceIssue> Issues)
{
    public bool CanActivate => Issues.All(issue => !issue.IsBlocking);

    public IReadOnlyList<string> ListBlocking() => Issues.Where(issue => issue.IsBlocking).Select(issue => issue.Describe()).ToList();
}
