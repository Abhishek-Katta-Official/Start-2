using Matrimony.Endpoints.Controllers;
using Matrimony.Identity.Api.Endpoints;
using Matrimony.Member.Api.Endpoints;
using Matrimony.MemberOnboarding.Api.Endpoints;
using Matrimony.Profile.Api.Endpoints;
using Matrimony.Preferences.Api.Endpoints;
using Matrimony.Search.Api.Endpoints;
using Matrimony.Matching.Api.Endpoints;
using Matrimony.Interest.Api.Endpoints;
using Matrimony.Shortlist.Api.Endpoints;
using Matrimony.Chat.Api.Endpoints;
using Matrimony.Tenant.Api.Endpoints;
using Matrimony.Branch.Api.Endpoints;
using Matrimony.Matchmaker.Api.Endpoints;
using Matrimony.Crm.Api.Endpoints;
using Matrimony.Subscription.Api.Endpoints;
using Matrimony.Verification.Api.Endpoints;
using Matrimony.PrivacySafety.Api.Endpoints;
using Matrimony.Notification.Api.Endpoints;
using Matrimony.Admin.Api.Endpoints;
using Matrimony.Reporting.Api.Endpoints;

namespace Matrimony.Api.Composition;

public static class BrickEndpointMapping
{
    public static IEndpointRouteBuilder MapBricks(this IEndpointRouteBuilder endpoints) =>
        endpoints
            .MapIdentityEndpoints()
            .MapMemberEndpoints()
            .MapMemberOnboardingEndpoints()
            .MapProfileEndpoints()
            .MapPreferencesEndpoints()
            .MapSearchEndpoints()
            .MapMatchingEndpoints()
            .MapInterestEndpoints()
            .MapShortlistEndpoints()
            .MapChatEndpoints()
            .MapTenantEndpoints()
            .MapBranchEndpoints()
            .MapMatchmakerEndpoints()
            .MapCrmEndpoints()
            .MapSubscriptionEndpoints()
            .MapVerificationEndpoints()
            .MapPrivacySafetyEndpoints()
            .MapNotificationEndpoints()
            .MapAdminEndpoints()
            .MapReportingEndpoints()
            .MapBrickControllers();
}
