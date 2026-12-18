using Matrimony.DataLayer.Conventions;
using Matrimony.Notification.Domain.Entities;
using Matrimony.Notification.Domain.Enums;
using Matrimony.Notification.Infrastructure.Persistence.Seeds;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Notification.Infrastructure.Persistence.Configurations;

public sealed class NotificationTemplateConfiguration : IEntityTypeConfiguration<NotificationTemplate>
{
    public void Configure(EntityTypeBuilder<NotificationTemplate> builder)
    {
        builder.ToTable("NotificationTemplates").HasData(NotificationTemplateSeed.Create());
        MapColumns(builder);
        MapText(builder);
        builder.HasIndex(template => new { template.TemplateCode, template.Channel, template.Locale, template.Version }).IsUnique();
        builder.HasIndex(template => new { template.TemplateCode, template.Channel, template.Locale }).IsUnique().HasFilter($"[Status] = '{nameof(NotificationTemplateStatus.Published)}'");
    }

    private static void MapColumns(EntityTypeBuilder<NotificationTemplate> builder)
    {
        builder.Property(template => template.TemplateCode).HasMaxLength(80).IsRequired();
        builder.Property(template => template.Channel).StoreAsRequiredString(20);
        builder.Property(template => template.Locale).HasMaxLength(10).IsRequired();
        builder.Property(template => template.Status).StoreAsRequiredString(20);
    }

    private static void MapText(EntityTypeBuilder<NotificationTemplate> builder)
    {
        builder.Property(template => template.SubjectTemplate).HasMaxLength(200);
        builder.Property(template => template.BodyTemplate).HasMaxLength(4000).IsRequired();
        builder.Property(template => template.AllowedVariablesJson).HasMaxLength(1000).IsRequired();
    }
}
