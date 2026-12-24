using Matrimony.Branch.BusinessLogicServices.Helpers;
using Matrimony.Branch.BusinessLogicServices.Interfaces;
using Matrimony.Branch.BusinessLogicServices.Services;
using Matrimony.SharedKernel.Authorization;
using Matrimony.SharedKernel.Branches;
using Matrimony.SharedKernel.Directory;
using Matrimony.SharedKernel.Members;
using Matrimony.SharedKernel.Tenancy;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Branch.BusinessLogicServices;

public static class BranchBusinessLogicRegistration
{
    public static IServiceCollection AddBranchBusinessLogic(this IServiceCollection services)
    {
        services.TryAddSingleton(TimeProvider.System);
        services.TryAddScoped<StaffMemberGuard>();
        return services.AddBranchHelpers().AddBranchServices().AddBranchContracts();
    }

    public static IServiceCollection AddBranchSchedule(this IServiceCollection services) =>
        services.AddHostedService<BranchSchedule>();

    private static IServiceCollection AddBranchServices(this IServiceCollection services) =>
        services
            .AddScoped<IBureauBranchService, BureauBranchService>()
            .AddScoped<IBranchDeskService, BranchDeskService>()
            .AddScoped<IBranchTransferService, BranchTransferService>()
            .AddScoped<IMemberTransferService, MemberTransferService>()
            .AddScoped<BranchOutboxDispatcher>()
            .AddScoped<BranchUpkeepRunner>();

    private static IServiceCollection AddBranchContracts(this IServiceCollection services) =>
        services
            .AddScoped<IBranchDirectory, BranchDirectory>()
            .AddScoped<IBranchProvisioner, BranchProvisioner>()
            .AddScoped<IBranchWorkCounter, BranchMoveCounter>()
            .AddScoped<IMemberEventSubscriber, BranchMemberEventSubscriber>()
            .AddScoped<IBranchEventSubscriber, BranchNotificationSubscriber>();

    private static IServiceCollection AddBranchHelpers(this IServiceCollection services) =>
        services
            .AddScoped<BranchAccess>().AddScoped<BranchCommitter>().AddScoped<BranchRecorder>()
            .AddScoped<BranchCalendarReader>().AddScoped<BranchWorkReader>().AddScoped<BranchFileReader>()
            .AddScoped<BranchStatusChanger>().AddScoped<BranchWriter>()
            .AddScoped<TransferWriter>().AddScoped<TransferCompleter>().AddScoped<TransferDescriber>().AddScoped<TransferSettler>();
}
