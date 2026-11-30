using Matrimony.Mcp.Identity;
using Matrimony.Mcp.Member;
using Matrimony.Mcp.Profile;
using Matrimony.Mcp.Preferences;
using Matrimony.Mcp.Search;
using Matrimony.Mcp.Matching;
using Matrimony.Mcp.Interest;
using Matrimony.Mcp.Shortlist;
using Matrimony.Mcp.Chat;
using Matrimony.Mcp.Tenant;
using Matrimony.Mcp.Branch;
using Matrimony.Mcp.Matchmaker;
using Matrimony.Mcp.Crm;
using Matrimony.Mcp.Subscription;
using Matrimony.Mcp.Payment;
using Matrimony.Mcp.Verification;
using Matrimony.Mcp.PrivacySafety;
using Matrimony.Mcp.Notification;
using Matrimony.Mcp.Admin;
using Matrimony.Mcp.Reporting;
using Matrimony.SharedKernel;

var builder = WebApplication.CreateBuilder(args);

// Same 20 modules as the REST API. Only their services are registered here;
// the MCP tools call into them instead of HTTP endpoints.
IModule[] modules =
[
    new Matrimony.Modules.Identity.IdentityModule(),
    new Matrimony.Modules.Member.MemberModule(),
    new Matrimony.Modules.Profile.ProfileModule(),
    new Matrimony.Modules.Preferences.PreferencesModule(),
    new Matrimony.Modules.Search.SearchModule(),
    new Matrimony.Modules.Matching.MatchingModule(),
    new Matrimony.Modules.Interest.InterestModule(),
    new Matrimony.Modules.Shortlist.ShortlistModule(),
    new Matrimony.Modules.Chat.ChatModule(),
    new Matrimony.Modules.Tenant.TenantModule(),
    new Matrimony.Modules.Branch.BranchModule(),
    new Matrimony.Modules.Matchmaker.MatchmakerModule(),
    new Matrimony.Modules.Crm.CrmModule(),
    new Matrimony.Modules.Subscription.SubscriptionModule(),
    new Matrimony.Modules.Payment.PaymentModule(),
    new Matrimony.Modules.Verification.VerificationModule(),
    new Matrimony.Modules.PrivacySafety.PrivacySafetyModule(),
    new Matrimony.Modules.Notification.NotificationModule(),
    new Matrimony.Modules.Admin.AdminModule(),
    new Matrimony.Modules.Reporting.ReportingModule(),
];

foreach (var module in modules)
{
    module.RegisterServices(builder.Services, builder.Configuration);
}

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
