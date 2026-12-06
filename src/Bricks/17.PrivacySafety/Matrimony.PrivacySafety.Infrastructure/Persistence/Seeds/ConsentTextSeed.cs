using Matrimony.SharedKernel;

namespace Matrimony.PrivacySafety.Infrastructure.Persistence.Seeds;

public static class ConsentTextSeed
{
    public static object[] Create() =>
    [
        Text("019b0000-0000-7000-8000-000000000201", ConsentPurposeCodes.Terms, "I agree to the terms of service of the platform and of the bureau that serves me."),
        Text("019b0000-0000-7000-8000-000000000202", ConsentPurposeCodes.PrivacyNotice, "I have read the privacy notice and understand how my personal data is used."),
        Text("019b0000-0000-7000-8000-000000000203", ConsentPurposeCodes.ProfileVisibility, "Show my published profile to members who are eligible to see it. I can hide it at any time."),
        Text("019b0000-0000-7000-8000-000000000204", ConsentPurposeCodes.MarketingEmail, "Send me plans, offers and events by email. I can stop this at any time."),
        Text("019b0000-0000-7000-8000-000000000205", ConsentPurposeCodes.MarketingSms, "Send me plans, offers and events by SMS. I can stop this at any time."),
        Text("019b0000-0000-7000-8000-000000000206", ConsentPurposeCodes.MarketingWhatsApp, "Send me plans, offers and events on WhatsApp. I can stop this at any time."),
        Text("019b0000-0000-7000-8000-000000000207", ConsentPurposeCodes.VerificationChecks, "Check the documents and details I submit for verification, only for that purpose."),
        Text("019b0000-0000-7000-8000-000000000208", ConsentPurposeCodes.ProductAnalytics, "Measure how I use features so the platform can improve them."),
    ];

    private static object Text(string id, string purposeCode, string wording) =>
        new
        {
            Id = Guid.Parse(id), PurposeCode = purposeCode, Version = 1, Wording = wording, PublishedOn = SeedIdentifiers.SeededOn,
            PublishedByUserId = (Guid?)null, CreatedOn = SeedIdentifiers.SeededOn, CreatedBy = "seed", IsDeleted = false,
        };
}
