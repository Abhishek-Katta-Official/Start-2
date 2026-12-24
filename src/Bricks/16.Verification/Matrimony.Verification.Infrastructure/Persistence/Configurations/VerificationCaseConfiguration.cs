using Matrimony.Verification.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Verification.Infrastructure.Persistence.Configurations;

public sealed class VerificationCaseConfiguration : IEntityTypeConfiguration<VerificationCase>
{
    private const string OpenCaseFilter = "[IsDeleted] = 0 AND [Status] IN ('EvidencePending', 'Submitted', 'InReview', 'Appealed')";

    public void Configure(EntityTypeBuilder<VerificationCase> builder)
    {
        builder.ToTable("VerificationCases");
        ConfigureColumns(builder);
        ConfigureIndexes(builder);
    }

    private static void ConfigureColumns(EntityTypeBuilder<VerificationCase> builder)
    {
        builder.Property(item => item.CaseNumber).HasMaxLength(20).IsRequired();
        builder.Property(item => item.TypeCode).HasMaxLength(40).IsRequired();
        builder.Property(item => item.ClaimValue).HasMaxLength(300).IsRequired();
        builder.Property(item => item.Status).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(item => item.StatusReasonCode).HasMaxLength(40);
        builder.Property(item => item.PolicyVersion).HasMaxLength(20).IsRequired();
    }

    private static void ConfigureIndexes(EntityTypeBuilder<VerificationCase> builder)
    {
        builder.HasIndex(item => item.CaseNumber).IsUnique();
        builder.HasIndex(item => new { item.MemberUserId, item.TypeCode }).IsUnique().HasFilter(OpenCaseFilter);
        builder.HasIndex(item => new { item.MemberUserId, item.Status });
        builder.HasIndex(item => new { item.Status, item.PlacedTenantId, item.PlacedBranchId, item.SubmittedOn });
        builder.HasIndex(item => item.EvidenceRetainedUntil);
    }
}
