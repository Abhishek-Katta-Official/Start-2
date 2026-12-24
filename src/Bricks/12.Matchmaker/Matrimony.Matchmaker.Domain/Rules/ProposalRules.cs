using Matrimony.SharedKernel.Extensions;
using Matrimony.SharedKernel.Matching;

namespace Matrimony.Matchmaker.Domain.Rules;

public static class ProposalRules
{
    public static readonly TimeSpan Validity = TimeSpan.FromDays(14);

    public static void EnsureSuitable(MatchProfileSnapshot? member, MatchProfileSnapshot candidate)
    {
        if (AreSameGender(member?.Gender, candidate.Gender)) throw MatchmakerErrors.CandidateUnavailable();
    }

    private static bool AreSameGender(string? first, string? second) =>
        first.TrimToNull() is { } known && string.Equals(known, second.TrimToNull(), StringComparison.OrdinalIgnoreCase);
}
