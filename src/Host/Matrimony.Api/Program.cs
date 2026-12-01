using Matrimony.Api.Composition;

var builder = WebApplication.CreateBuilder(args);
builder.AddMatrimonyServices();
var app = builder.Build();
await app.UseMatrimonyPipelineAsync();
app.MapBricks();
app.Run();
