namespace Matrimony.Profile.Domain.Values;

public sealed record ProfileCompletionResult(int Percent, IReadOnlyList<SectionCompletion> Sections, IReadOnlyList<MissingProfileField> MissingRequired, int RequiredCount)
{
    public IReadOnlyList<string> MissingLabels => MissingRequired.Select(missing => missing.Label).ToList();

    public decimal RequiredFilledRatio => RequiredCount == 0 ? 1m : (RequiredCount - MissingRequired.Count) / (decimal)RequiredCount;
}
