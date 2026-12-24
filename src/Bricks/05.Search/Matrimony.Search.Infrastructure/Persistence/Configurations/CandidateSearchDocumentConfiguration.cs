using Matrimony.DataLayer.Conventions;
using Matrimony.Search.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Search.Infrastructure.Persistence.Configurations;

public sealed class CandidateSearchDocumentConfiguration : IEntityTypeConfiguration<CandidateSearchDocument>
{
    public void Configure(EntityTypeBuilder<CandidateSearchDocument> builder)
    {
        builder.ToTable("CandidateSearchDocuments");
        builder.HasIndex(document => document.CandidateUserId).IsUnique();
        builder.Property(document => document.ProfileNumber).HasMaxLength(40).IsRequired();
        builder.Property(document => document.ProfileStatus).HasMaxLength(32).IsRequired();
        builder.Property(document => document.MemberStatus).HasMaxLength(32);
        ConfigureFacts(builder);
    }

    private static void ConfigureFacts(EntityTypeBuilder<CandidateSearchDocument> builder)
    {
        builder.Property(document => document.DisplayName).HasMaxLength(200).IsRequired();
        builder.Property(document => document.Initials).HasMaxLength(10).IsRequired();
        builder.ComplexProperty(document => document.Facts, facts => facts.UsePlainColumnNames());
        builder.HasIndex(document => new { document.IsDiscoverable, document.ProfileUpdatedOn });
        builder.HasIndex(document => new { document.TenantId, document.BranchId });
        ConfigureActivity(builder);
    }

    private static void ConfigureActivity(EntityTypeBuilder<CandidateSearchDocument> builder)
    {
        builder.Property(document => document.ActivityAudience).StoreAsString(20);
        builder.HasIndex(document => document.LastActiveOn);
        builder.Property(document => document.VerifiedTypeCodes).HasMaxLength(200);
    }
}
