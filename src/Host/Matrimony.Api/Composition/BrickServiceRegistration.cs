using Matrimony.Identity.Api;
using Matrimony.MemberOnboarding.Api;
using Matrimony.Member.Api;
using Matrimony.Profile.Api;
using Matrimony.Preferences.Api;
using Matrimony.Search.Api;
using Matrimony.Matching.Api;
using Matrimony.Interest.Api;
using Matrimony.Shortlist.Api;
using Matrimony.Chat.Api;
using Matrimony.Tenant.Api;
using Matrimony.Branch.Api;
using Matrimony.Matchmaker.Api;
using Matrimony.Crm.Api;
using Matrimony.Subscription.Api;
using Matrimony.Payment.Api;
using Matrimony.Verification.Api;
using Matrimony.PrivacySafety.Api;
using Matrimony.Notification.Api;
using Matrimony.Admin.Api;
using Matrimony.Reporting.Api;

namespace Matrimony.Api.Composition;

public static class BrickServiceRegistration
{
    public static IServiceCollection AddBricks(this IServiceCollection services, IConfiguration configuration) =>
        services
            .AddIdentityApi(configuration)
            .AddMemberApi(configuration)
            .AddMemberOnboardingSystem(configuration)
            .AddProfileApi(configuration)
            .AddPreferencesApi(configuration)
            .AddSearchApi(configuration)
            .AddMatchingApi(configuration)
            .AddInterestApi(configuration)
            .AddShortlistApi(configuration)
            .AddChatApi(configuration)
            .AddTenantApi(configuration)
            .AddBranchApi(configuration)
            .AddMatchmakerApi(configuration)
            .AddCrmApi(configuration)
            .AddSubscriptionApi(configuration)
            .AddPaymentApi(configuration)
            .AddVerificationApi(configuration)
            .AddPrivacySafetyApi(configuration)
            .AddNotificationApi(configuration)
            .AddAdminApi(configuration)
            .AddReportingApi(configuration);
}
