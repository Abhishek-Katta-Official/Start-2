using Matrimony.Chat.BusinessLogicServices.Helpers;
using Matrimony.Chat.BusinessLogicServices.Interfaces;
using Matrimony.Chat.BusinessLogicServices.Services;
using Matrimony.SharedKernel.Chat;
using Matrimony.SharedKernel.Interests;
using Matrimony.SharedKernel.Safety;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Matrimony.Chat.BusinessLogicServices;

public static class ChatBusinessLogicRegistration
{
    public static IServiceCollection AddChatBusinessLogic(this IServiceCollection services)
    {
        services.TryAddSingleton(TimeProvider.System);
        return services.AddChatHelpers().AddChatServices();
    }

    public static IServiceCollection AddChatSchedule(this IServiceCollection services) =>
        services.AddHostedService<ChatSchedule>();

    private static IServiceCollection AddChatServices(this IServiceCollection services) =>
        services
            .AddScoped<IConversationService, ConversationService>()
            .AddScoped<IChatMessageService, ChatMessageService>()
            .AddScoped<IConnectionCapabilityReader, ChatCapabilityReader>()
            .AddScoped<IPrivacySafetyEventSubscriber, ChatPrivacySafetySubscriber>()
            .AddScoped<IInterestEventSubscriber, ChatInterestSubscriber>()
            .AddScoped<IChatEventSubscriber, ChatRealtimeSubscriber>()
            .AddScoped<IChatEventSubscriber, ChatNotificationSubscriber>()
            .AddScoped<ChatOutboxDispatcher>();

    private static IServiceCollection AddChatHelpers(this IServiceCollection services) =>
        services
            .AddScoped<ChatActorResolver>().AddScoped<ChatMemberStatusGuard>().AddScoped<ChatEligibility>().AddScoped<ChatRecorder>().AddScoped<ChatCommitter>().AddScoped<ConversationAccess>()
            .AddScoped<ConversationOpener>().AddScoped<MessageSender>().AddScoped<ChatReporter>().AddScoped<ConversationPairUpdater>()
            .AddScoped<ChatReceiptRecorder>().AddScoped<ConversationResponder>().AddScoped<ChatNotificationGate>().AddScoped<ChatNotificationClearer>();
}
