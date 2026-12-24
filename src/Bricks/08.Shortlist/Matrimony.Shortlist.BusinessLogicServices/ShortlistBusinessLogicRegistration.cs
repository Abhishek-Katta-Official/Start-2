using Matrimony.SharedKernel.Members;
using Matrimony.SharedKernel.Shortlists;
using Matrimony.Shortlist.BusinessLogicServices.Helpers;
using Matrimony.Shortlist.BusinessLogicServices.Interfaces;
using Matrimony.Shortlist.BusinessLogicServices.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Matrimony.Shortlist.BusinessLogicServices;

public static class ShortlistBusinessLogicRegistration
{
    public static IServiceCollection AddShortlistBusinessLogic(this IServiceCollection services)
    {
        services.TryAddSingleton(TimeProvider.System);
        return services.AddShortlistHelpers().AddShortlistServices();
    }

    public static IServiceCollection AddShortlistSchedule(this IServiceCollection services) =>
        services.AddHostedService<ShortlistSchedule>();

    private static IServiceCollection AddShortlistServices(this IServiceCollection services) =>
        services
            .AddScoped<IShortlistService, ShortlistService>()
            .AddScoped<IAssistedShortlistService, AssistedShortlistService>()
            .AddScoped<IMemberShortlistService, MemberShortlistService>()
            .AddScoped<IShortlistItemService, ShortlistItemService>()
            .AddScoped<IShortlistSettingsService, ShortlistSettingsService>()
            .AddScoped<IShortlistNoteService, ShortlistNoteService>()
            .AddScoped<IShortlistTagService, ShortlistTagService>()
            .AddScoped<IShortlistReminderService, ShortlistReminderService>()
            .AddScoped<IShortlistComparisonService, ShortlistComparisonService>()
            .AddScoped<IShortlistMaintenanceService, ShortlistMaintenanceService>()
            .AddScoped<ShortlistOutboxDispatcher>()
            .AddScoped<IShortlistEventSubscriber, ShortlistNotificationSubscriber>()
            .AddScoped<IMemberEventSubscriber, ShortlistMemberEventSubscriber>();

    private static IServiceCollection AddShortlistHelpers(this IServiceCollection services) =>
        services
            .AddScoped<DefaultShortlistProvider>().AddScoped<DefaultShortlistTagProvider>().AddScoped<ShortlistCapacityGuard>()
            .AddScoped<ShortlistAvailability>().AddScoped<ShortlistFeatureReader>().AddScoped<ShortlistJournal>().AddScoped<ShortlistCommitter>()
            .AddScoped<ShortlistAdder>().AddScoped<ShortlistReader>().AddScoped<ShortlistSummaryReader>().AddScoped<ShortlistItemExtrasReader>()
            .AddScoped<ShortlistItemReader>().AddScoped<ShortlistItemAdder>().AddScoped<ShortlistItemLoader>().AddScoped<ShortlistItemRemover>()
            .AddScoped<ShortlistComparisonContextReader>();
}
