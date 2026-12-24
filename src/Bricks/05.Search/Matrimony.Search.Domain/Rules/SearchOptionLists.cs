using Matrimony.SharedKernel.Verification;

namespace Matrimony.Search.Domain.Rules;

public static class SearchOptionLists
{
    public static readonly IReadOnlyList<string> Genders = ["Male", "Female"];

    public static readonly IReadOnlyList<string> MaritalStatuses = ["NeverMarried", "Divorced", "Widowed", "Separated"];

    public static readonly IReadOnlyList<string> Religions = ["Hindu", "Muslim", "Christian", "Sikh", "Jain", "Buddhist", "Parsi", "Jewish", "NoReligion", "Other"];

    public static readonly IReadOnlyList<string> ManglikStatuses = ["Yes", "No", "Partial", "Unknown"];

    public static readonly IReadOnlyList<string> YesNo = ["true", "false"];

    public static readonly IReadOnlyList<string> ActivityDays = ["7", "30", "90"];

    public static readonly IReadOnlyList<string> VerifiedDetails = [VerificationTypeCodes.Age, VerificationTypeCodes.Education, VerificationTypeCodes.Employment];

    public static readonly IReadOnlyList<string> ProfileStatuses = ["Draft", "Submitted", "Published", "Rejected", "Suspended", "Unpublished", "Archived", "Removed"];

    public static readonly IReadOnlyList<string> MemberStatuses = ["Pending", "Incomplete", "Active", "Inactive", "Suspended", "ClosureRequested", "DeletionRequested", "Closed", "Merged"];
}
