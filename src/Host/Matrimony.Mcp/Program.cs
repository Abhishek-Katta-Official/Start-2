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

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddIdentityMcp(builder.Configuration)
    .AddMemberMcp(builder.Configuration)
    .AddProfileMcp(builder.Configuration)
    .AddPreferencesMcp(builder.Configuration)
    .AddSearchMcp(builder.Configuration)
    .AddMatchingMcp(builder.Configuration)
    .AddInterestMcp(builder.Configuration)
    .AddShortlistMcp(builder.Configuration)
    .AddChatMcp(builder.Configuration)
    .AddTenantMcp(builder.Configuration)
    .AddBranchMcp(builder.Configuration)
    .AddMatchmakerMcp(builder.Configuration)
    .AddCrmMcp(builder.Configuration)
    .AddSubscriptionMcp(builder.Configuration)
    .AddPaymentMcp(builder.Configuration)
    .AddVerificationMcp(builder.Configuration)
    .AddPrivacySafetyMcp(builder.Configuration)
    .AddNotificationMcp(builder.Configuration)
    .AddAdminMcp(builder.Configuration)
    .AddReportingMcp(builder.Configuration);

builder.Services
    .AddMcpServer()
    .WithHttpTransport()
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

var app = builder.Build();

app.MapMcp("/mcp");

app.Run();
