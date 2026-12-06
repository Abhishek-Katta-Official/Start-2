using Matrimony.PrivacySafety.Domain.Enums;
using Matrimony.SharedKernel;

namespace Matrimony.PrivacySafety.Infrastructure.Persistence.Seeds;

public static class ConsentPurposeSeed
{
    private const string EveryChannel = "Web,Mobile,Branch,Admin";

    private const string MemberChannels = "Web,Mobile,Branch";

    public static object[] Create() =>
    [
        Purpose("019b0000-0000-7000-8000-000000000101", ConsentPurposeCodes.Terms, "Terms of service", "The rules for using the platform.", ConsentCategory.Essential, true, EveryChannel, null, 1),
        Purpose("019b0000-0000-7000-8000-000000000102", ConsentPurposeCodes.PrivacyNotice, "Privacy notice", "How the platform collects and uses your personal data.", ConsentCategory.Essential, true, EveryChannel, null, 2),
        Purpose("019b0000-0000-7000-8000-000000000103", ConsentPurposeCodes.ProfileVisibility, "Show my profile to eligible members", "Lets eligible members discover and view your published profile.", ConsentCategory.ProfileVisibility, false, EveryChannel, null, 3),
        Purpose("019b0000-0000-7000-8000-000000000104", ConsentPurposeCodes.MarketingEmail, "Offers by email", "Plans, offers and events sent by email.", ConsentCategory.Marketing, false, MemberChannels, null, 4),
        Purpose("019b0000-0000-7000-8000-000000000105", ConsentPurposeCodes.MarketingSms, "Offers by SMS", "Plans, offers and events sent by text message.", ConsentCategory.Marketing, false, MemberChannels, null, 5),
        Purpose("019b0000-0000-7000-8000-000000000106", ConsentPurposeCodes.MarketingWhatsApp, "Offers on WhatsApp", "Plans, offers and events sent on WhatsApp.", ConsentCategory.Marketing, false, MemberChannels, null, 6),
        Purpose("019b0000-0000-7000-8000-000000000107", ConsentPurposeCodes.VerificationChecks, "Verification checks", "Lets the bureau check the documents and details you submit for verification.", ConsentCategory.Verification, false, EveryChannel, 365, 7),
        Purpose("019b0000-0000-7000-8000-000000000108", ConsentPurposeCodes.ProductAnalytics, "Product analytics", "Lets the platform measure how features are used, without selling your data.", ConsentCategory.Analytics, false, MemberChannels, null, 8),
    ];

    private static object Purpose(string id, string code, string name, string description, ConsentCategory category, bool isRequired, string channels, int? validityDays, int order) =>
        new
        {
            Id = Guid.Parse(id), Code = code, Name = name, Description = description, Category = category, IsRequired = isRequired, CurrentTextVersion = 1,
            AllowedChannels = channels, ValidityDays = validityDays, EffectiveFrom = SeedIdentifiers.SeededOn, EffectiveTo = (DateTimeOffset?)null, DisplayOrder = order,
            CreatedOn = SeedIdentifiers.SeededOn, CreatedBy = "seed", IsDeleted = false,
        };
}
