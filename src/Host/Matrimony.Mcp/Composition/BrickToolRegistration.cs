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

public static class BrickToolRegistration
{
    public static IMcpServerBuilder AddBrickTools(this IMcpServerBuilder builder) =>
        builder
            .AddIdentityTools()
            .AddMemberTools()
            .AddProfileTools()
            .AddPreferencesTools()
            .AddSearchTools()
            .AddMatchingTools()
            .AddInterestTools()
            .AddShortlistTools()
            .AddChatTools()
            .AddTenantTools()
            .AddBranchTools()
            .AddMatchmakerTools()
            .AddCrmTools()
            .AddSubscriptionTools()
            .AddPaymentTools()
            .AddVerificationTools()
            .AddPrivacySafetyTools()
            .AddNotificationTools()
            .AddAdminTools()
            .AddReportingTools();
}
