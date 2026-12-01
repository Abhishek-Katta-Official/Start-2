using Matrimony.Admin.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Admin.Infrastructure.Persistence.Configurations;

public sealed class ConfigurationDocumentConfiguration : IEntityTypeConfiguration<ConfigurationDocument>
{
    public void Configure(EntityTypeBuilder<ConfigurationDocument> builder)
    {
        builder.ToTable("ConfigurationDocuments");
        builder.Property(document => document.Area).HasMaxLength(64).IsRequired();
        builder.Property(document => document.Key).HasMaxLength(64).IsRequired();
        builder.Ignore(document => document.HasDraft);
        builder.HasIndex(document => new { document.Area, document.Key }).IsUnique();
    }
}
