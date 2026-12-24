using Matrimony.Matchmaker.Domain.Values;
using Matrimony.SharedKernel.Extensions;

namespace Matrimony.Matchmaker.Domain.Rules;

public static class ProposalAnswerReasons
{
    public static readonly IReadOnlyList<AnswerReasonDefinition> All =
    [
        new("not_my_preference", "Not what I am looking for"),
        new("location", "The location does not suit us"),
        new("family_decision", "Our family decided not to go ahead"),
        new("already_in_talks", "We are already talking to someone"),
        new("other", "Another reason")
    ];

    public static string? Read(string? code) =>
        code.TrimToNull() is not { } value || All.Any(reason => reason.Code == value) ? code.TrimToNull() : throw MatchmakerErrors.Invalid("reason_required", "Choose one of the listed reasons.");

    public static string? FindTitle(string? code) => All.FirstOrDefault(reason => reason.Code == code)?.Title;
}
