using Matrimony.SharedKernel.Extensions;

namespace Matrimony.Branch.Domain.Rules;

public static class BranchText
{
    public const int MaximumLength = 500;
    public const int MinimumReason = 5;

    public static string RequireReason(string? text) =>
        text.TrimToNull() is { Length: >= MinimumReason and <= MaximumLength } value ? value : throw BranchErrors.Invalid("reason_required", $"Give a reason of {MinimumReason} to {MaximumLength} characters.");

    public static string? ReadNote(string? text) =>
        text.TrimToNull() is { Length: > MaximumLength } ? throw BranchErrors.Invalid("note_too_long", $"Keep the note under {MaximumLength} characters.") : text.TrimToNull();

    public static string Require(string? text, string label, int maximum) =>
        text.TrimToNull() is { } value && value.Length <= maximum ? value : throw BranchErrors.Invalid("field_required", $"Enter the {label}, up to {maximum} characters.");
}
