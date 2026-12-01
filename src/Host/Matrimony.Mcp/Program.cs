using Matrimony.Integrations.Registration;
using Matrimony.Mcp.Composition;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddIntegrationSockets(builder.Configuration).AddBricks(builder.Configuration);
builder.Services.AddMcpServer().WithHttpTransport().AddBrickTools();
var app = builder.Build();
app.MapMcp("/mcp");
app.Run();
