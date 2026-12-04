using System.Text.RegularExpressions;
using Matrimony.Interest.Domain.Values;
using Matrimony.SharedKernel;
using Matrimony.SharedKernel.Extensions;

namespace Matrimony.Interest.Domain.Rules;

public static partial class InterestMessageRules
{
    public const int AbsoluteMaximumLength = 1000;

    public static string? NormalizeIntroduction(string? message, InterestPolicySettings settings) =>
        message.TrimToNull() switch
        {
            null when settings.IntroductoryMessageRequired => throw new BusinessRuleException("interest.message_required", "Write a short introduction to send with your interest."),
            null => null,
            _ when !settings.AllowIntroductoryMessage => throw new BusinessRuleException("interest.message_not_allowed", "Interests are sent without a message here."),
            var text => EnsureSafe(text, settings.MaximumMessageLength),
        };

    public static string RequireText(string? message, int maximumLength) =>
        message.TrimToNull() is { } text ? EnsureSafe(text, maximumLength) : throw new BusinessRuleException("interest.message_required", "Write a message.");

    public static string? NormalizeOptional(string? message, int maximumLength) =>
        message.TrimToNull() is { } text ? EnsureSafe(text, maximumLength) : null;

    public static string EnsureSafe(string text, int maximumLength) =>
        text.Length > maximumLength
            ? throw new BusinessRuleException("interest.message_too_long", $"The message can be at most {maximumLength} characters.")
            : ContainsContactDetails(text)
                ? throw new BusinessRuleException("interest.message_contact_details", "Don't share phone numbers, email addresses or links in an interest message. Contact details open only through the platform's privacy rules.")
                : text;

    public static bool ContainsContactDetails(string text) => EmailPattern().IsMatch(text) || PhonePattern().IsMatch(text) || LinkPattern().IsMatch(text);

    [GeneratedRegex(@"[A-Za-z0-9._%+-]+@[A-Za-z0-9.-]+\.[A-Za-z]{2,}")]
    private static partial Regex EmailPattern();

    [GeneratedRegex(@"(?:\+?\d[\s\-().]*){8,}")]
    private static partial Regex PhonePattern();

    [GeneratedRegex(@"(https?://|www\.)\S+", RegexOptions.IgnoreCase)]
    private static partial Regex LinkPattern();
}
