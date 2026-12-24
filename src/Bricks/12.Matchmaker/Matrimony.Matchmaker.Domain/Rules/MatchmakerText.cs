using Matrimony.SharedKernel.Extensions;

namespace Matrimony.Matchmaker.Domain.Rules;

public static class MatchmakerText
{
    public const int MaximumLength = 500;
    public const int ShortMinimum = 5;
    public const int ProposalMinimum = 10;

    public static string RequireReason(string? text, int minimum) =>
        Read(text, minimum) ?? throw MatchmakerErrors.Invalid("reason_required", $"Give a reason of {minimum} to {MaximumLength} characters.");

    public static string RequireNote(string? text) =>
        Read(text, ShortMinimum) ?? throw MatchmakerErrors.Invalid("note_required", $"Write how the member gave permission, in {ShortMinimum} to {MaximumLength} characters.");

    public static string? ReadNote(string? text) =>
        text.TrimToNull() is { Length: > MaximumLength } ? throw MatchmakerErrors.Invalid("note_too_long", $"Keep the note under {MaximumLength} characters.") : text.TrimToNull();

    private static string? Read(string? text, int minimum) =>
        text.TrimToNull() is { Length: <= MaximumLength } value && value.Length >= minimum ? value : null;
}
