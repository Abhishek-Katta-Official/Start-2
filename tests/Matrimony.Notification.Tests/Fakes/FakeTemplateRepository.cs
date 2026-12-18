using Matrimony.Notification.Domain.Entities;
using Matrimony.Notification.Domain.Enums;
using Matrimony.Notification.Domain.Repositories;

namespace Matrimony.Notification.Tests.Fakes;

public sealed class FakeTemplateRepository : INotificationTemplateRepository
{
    public List<NotificationTemplate> Templates { get; } = [];

    public Task<IReadOnlyList<NotificationTemplate>> ListPublishedAsync(string templateCode, CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<NotificationTemplate>>(Templates.Where(template => template.TemplateCode == templateCode && template.Status == NotificationTemplateStatus.Published).ToList());
}
