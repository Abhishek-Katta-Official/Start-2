using Matrimony.DataLayer.Health;
using Matrimony.Integrations.Registration;
using Matrimony.Mcp.Composition;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddIntegrationSockets(builder.Configuration).AddBricks(builder.Configuration);
builder.Services.AddMcpServer().WithHttpTransport().AddBrickTools();
builder.Services.AddPlatformHealthChecks(builder.Configuration);
var app = builder.Build();
app.MapMcp("/mcp");
app.MapPlatformHealthEndpoints();
app.Run();
