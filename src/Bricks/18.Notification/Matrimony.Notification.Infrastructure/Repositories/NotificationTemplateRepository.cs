using Matrimony.Notification.Domain.Entities;
using Matrimony.Notification.Domain.Enums;
using Matrimony.Notification.Domain.Repositories;
using Matrimony.Notification.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Notification.Infrastructure.Repositories;

public sealed class NotificationTemplateRepository(NotificationDbContext context) : INotificationTemplateRepository
{
    public async Task<IReadOnlyList<NotificationTemplate>> ListPublishedAsync(string templateCode, CancellationToken cancellationToken) =>
        await context.NotificationTemplates
            .AsNoTracking()
            .Where(template => template.TemplateCode == templateCode && template.Status == NotificationTemplateStatus.Published)
            .ToListAsync(cancellationToken);
}
