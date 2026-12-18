using Matrimony.Api.Security;
using Matrimony.DataLayer;
using Matrimony.Integrations.SignalR.Registration;

namespace Matrimony.Api.Composition;

public static class ApplicationPipeline
{
    public static async Task UseMatrimonyPipelineAsync(this WebApplication app)
    {
        await app.ApplyMigrationsWhenConfiguredAsync();
        app.UseDevelopmentTools();
        app.UseExceptionHandler();
        app.UseCors();
        app.UseRequestSecurity();
        app.MapRealtimeHub();
    }

    private static async Task ApplyMigrationsWhenConfiguredAsync(this WebApplication app)
    {
        if (app.Configuration.GetValue<bool>("Database:ApplyMigrationsOnStartup"))
        {
            await app.Services.ApplyMigrationsAsync();
        }
    }

    private static void UseDevelopmentTools(this WebApplication app)
    {
        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger().UseSwaggerUI();
            return;
        }
        app.UseHttpsRedirection();
    }
}
