using Matrimony.SharedKernel.Verification;
using Matrimony.Verification.Domain.Values;

namespace Matrimony.Verification.Domain.Rules;

public static class VerificationTypeCatalogue
{
    private const string Handling = "Only reviewers can open the file, every opening is recorded, and the file is deleted 30 days after the decision.";

    public static readonly IReadOnlyList<VerificationTypeDefinition> All =
    [
        new(VerificationTypeCodes.Age, "Age", "Age checked", "Shows other members that your date of birth was compared with a document.",
            "The date of birth on the profile matches the document we were shown. This does not confirm identity or any other detail.",
            $"I agree that a reviewer compares my date of birth with the document I upload. {Handling}",
            ["School leaving certificate", "Birth certificate"], null, true),
        new(VerificationTypeCodes.Education, "Education", "Education checked", "Shows other members that your highest education was compared with a certificate.",
            "The highest education on the profile matches the certificate we were shown. We did not contact the institution.",
            $"I agree that a reviewer compares my education with the certificate I upload. {Handling}",
            ["Degree or diploma certificate", "Final mark sheet"], null, true),
        new(VerificationTypeCodes.Employment, "Job", "Job checked", "Shows other members that your occupation was compared with a work document.",
            "The occupation on the profile matched a work document on the date of the check. Jobs change, so this check ends after 12 months.",
            $"I agree that a reviewer compares my occupation with the document I upload. I may cover salary figures. {Handling}",
            ["Employment letter", "Payslip with the salary covered", "Business registration"], 12, true),
        new(VerificationTypeCodes.GovernmentIdentity, "Government ID", "ID checked", "Not available yet.", "Not available yet.", "Not available yet.", [], null, false),
        new(VerificationTypeCodes.Address, "Address", "Address checked", "Not available yet.", "Not available yet.", "Not available yet.", [], null, false),
    ];

    public static IReadOnlyList<VerificationTypeDefinition> Enabled { get; } = All.Where(type => type.IsEnabled).ToList();

    public static VerificationTypeDefinition Require(string typeCode) =>
        All.FirstOrDefault(type => type.Code == typeCode) ?? throw VerificationErrors.Invalid("type_unknown", "This check does not exist.");

    public static VerificationTypeDefinition RequireEnabled(string typeCode) =>
        Require(typeCode) is { IsEnabled: true } type ? type : throw VerificationErrors.Invalid("type_disabled", "This check is not available yet.");
}
