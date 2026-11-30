using Matrimony.Identity.Api;
using Matrimony.Identity.Api.Endpoints;
using Matrimony.Member.Api;
using Matrimony.Member.Api.Endpoints;
using Matrimony.Profile.Api;
using Matrimony.Profile.Api.Endpoints;
using Matrimony.Preferences.Api;
using Matrimony.Preferences.Api.Endpoints;
using Matrimony.Search.Api;
using Matrimony.Search.Api.Endpoints;
using Matrimony.Matching.Api;
using Matrimony.Matching.Api.Endpoints;
using Matrimony.Interest.Api;
using Matrimony.Interest.Api.Endpoints;
using Matrimony.Shortlist.Api;
using Matrimony.Shortlist.Api.Endpoints;
using Matrimony.Chat.Api;
using Matrimony.Chat.Api.Endpoints;
using Matrimony.Tenant.Api;
using Matrimony.Tenant.Api.Endpoints;
using Matrimony.Branch.Api;
using Matrimony.Branch.Api.Endpoints;
using Matrimony.Matchmaker.Api;
using Matrimony.Matchmaker.Api.Endpoints;
using Matrimony.Crm.Api;
using Matrimony.Crm.Api.Endpoints;
using Matrimony.Subscription.Api;
using Matrimony.Subscription.Api.Endpoints;
using Matrimony.Payment.Api;
using Matrimony.Payment.Api.Endpoints;
using Matrimony.Verification.Api;
using Matrimony.Verification.Api.Endpoints;
using Matrimony.PrivacySafety.Api;
using Matrimony.PrivacySafety.Api.Endpoints;
using Matrimony.Notification.Api;
using Matrimony.Notification.Api.Endpoints;
using Matrimony.Admin.Api;
using Matrimony.Admin.Api.Endpoints;
using Matrimony.Reporting.Api;
using Matrimony.Reporting.Api.Endpoints;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddIdentityApi()
    .AddMemberApi()
    .AddProfileApi()
    .AddPreferencesApi()
    .AddSearchApi()
    .AddMatchingApi()
    .AddInterestApi()
    .AddShortlistApi()
    .AddChatApi()
    .AddTenantApi()
    .AddBranchApi()
    .AddMatchmakerApi()
    .AddCrmApi()
    .AddSubscriptionApi()
    .AddPaymentApi()
    .AddVerificationApi()
    .AddPrivacySafetyApi()
    .AddNotificationApi()
    .AddAdminApi()
    .AddReportingApi();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var portalOrigins = builder.Configuration.GetSection("Cors:PortalOrigins").Get<string[]>() ?? [];

builder.Services.AddCors(options =>
    options.AddDefaultPolicy(policy =>
        policy.WithOrigins(portalOrigins).AllowAnyHeader().AllowAnyMethod()));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
else
{
    app.UseHttpsRedirection();
}

app.UseCors();

app
    .MapIdentityEndpoints()
    .MapMemberEndpoints()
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
    .MapPaymentEndpoints()
    .MapVerificationEndpoints()
    .MapPrivacySafetyEndpoints()
    .MapNotificationEndpoints()
    .MapAdminEndpoints()
    .MapReportingEndpoints();

app.Run();
