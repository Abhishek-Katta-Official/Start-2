using Matrimony.Identity.Mcp;
using Matrimony.Member.Mcp;
using Matrimony.Profile.Mcp;
using Matrimony.Preferences.Mcp;
using Matrimony.Search.Mcp;
using Matrimony.Matching.Mcp;
using Matrimony.Interest.Mcp;
using Matrimony.Shortlist.Mcp;
using Matrimony.Chat.Mcp;
using Matrimony.Tenant.Mcp;
using Matrimony.Branch.Mcp;
using Matrimony.Matchmaker.Mcp;
using Matrimony.Crm.Mcp;
using Matrimony.Subscription.Mcp;
using Matrimony.Payment.Mcp;
using Matrimony.Verification.Mcp;
using Matrimony.PrivacySafety.Mcp;
using Matrimony.Notification.Mcp;
using Matrimony.Admin.Mcp;
using Matrimony.Reporting.Mcp;

namespace Matrimony.Mcp.Composition;

public static class BrickServiceRegistration
{
    public static IServiceCollection AddBricks(this IServiceCollection services, IConfiguration configuration) =>
        services
            .AddIdentityMcp(configuration)
            .AddMemberMcp(configuration)
            .AddProfileMcp(configuration)
            .AddPreferencesMcp(configuration)
            .AddSearchMcp(configuration)
            .AddMatchingMcp(configuration)
            .AddInterestMcp(configuration)
            .AddShortlistMcp(configuration)
            .AddChatMcp(configuration)
            .AddTenantMcp(configuration)
            .AddBranchMcp(configuration)
            .AddMatchmakerMcp(configuration)
            .AddCrmMcp(configuration)
            .AddSubscriptionMcp(configuration)
            .AddPaymentMcp(configuration)
            .AddVerificationMcp(configuration)
            .AddPrivacySafetyMcp(configuration)
            .AddNotificationMcp(configuration)
            .AddAdminMcp(configuration)
            .AddReportingMcp(configuration);
}
