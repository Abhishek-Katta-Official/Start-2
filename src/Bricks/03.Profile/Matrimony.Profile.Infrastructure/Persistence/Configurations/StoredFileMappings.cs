using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Profile.Infrastructure.Persistence.Configurations;

public static class StoredFileMappings
{
    public static void MapStoredFile<TEntity>(this EntityTypeBuilder<TEntity> builder)
        where TEntity : class
    {
        builder.Property<string>("StorageKey").HasMaxLength(300).IsRequired();
        builder.Property<string>("FileName").HasMaxLength(200).IsRequired();
        builder.Property<string>("ContentType").HasMaxLength(60).IsRequired();
        builder.Property<string?>("RejectionReason").HasMaxLength(500);
    }
}
