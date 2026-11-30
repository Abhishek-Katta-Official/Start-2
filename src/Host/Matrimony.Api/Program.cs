using Matrimony.SharedKernel;

var builder = WebApplication.CreateBuilder(args);

// The 20 product bricks. Each one registers its own services and endpoints.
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

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

foreach (var module in modules)
{
    module.MapEndpoints(app);
}

app.MapGet("/api/modules", () => modules.Select(m => new { m.Name, Route = $"/api/{m.RoutePrefix}" }))
   .WithTags("Platform");

app.Run();
