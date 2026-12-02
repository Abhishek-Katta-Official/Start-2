using Matrimony.DataLayer.Conventions;
using Matrimony.Profile.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Profile.Infrastructure.Persistence.Configurations;

public sealed class ProfileDocumentConfiguration : IEntityTypeConfiguration<ProfileDocument>
{
    public void Configure(EntityTypeBuilder<ProfileDocument> builder)
    {
        builder.ToTable("ProfileDocuments");
        builder.Property(document => document.DocumentType).StoreAsRequiredString(20);
        builder.Property(document => document.ApprovalStatus).StoreAsRequiredString(20);
        builder.MapStoredFile();
        builder.HasIndex(document => new { document.ProfileId, document.ApprovalStatus });
    }
}
