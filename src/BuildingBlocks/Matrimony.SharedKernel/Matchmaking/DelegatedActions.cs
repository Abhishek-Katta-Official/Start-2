namespace Matrimony.SharedKernel.Matchmaking;

public static class DelegatedActions
{
    public const string SendInterests = "interest.send";
    public const string AnswerInterests = "interest.answer";
    public const string ManageShortlist = "shortlist.manage";

    public static readonly IReadOnlyList<string> All = [SendInterests, AnswerInterests, ManageShortlist];
}
