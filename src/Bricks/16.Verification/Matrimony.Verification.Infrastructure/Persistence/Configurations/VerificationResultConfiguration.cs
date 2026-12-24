using Matrimony.Verification.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Verification.Infrastructure.Persistence.Configurations;

public sealed class VerificationResultConfiguration : IEntityTypeConfiguration<VerificationResult>
{
    public void Configure(EntityTypeBuilder<VerificationResult> builder)
    {
        builder.ToTable("VerificationResults");
        builder.HasOne<VerificationCase>().WithMany().HasForeignKey(result => result.VerificationCaseId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(result => new { result.MemberUserId, result.TypeCode, result.DecidedOn });
        ConfigureColumns(builder);
    }

    private static void ConfigureColumns(EntityTypeBuilder<VerificationResult> builder)
    {
        builder.Property(result => result.TypeCode).HasMaxLength(40).IsRequired();
        builder.Property(result => result.Outcome).HasMaxLength(32).IsRequired();
        builder.Property(result => result.ScopeStatement).HasMaxLength(500).IsRequired();
        builder.Property(result => result.ClaimValue).HasMaxLength(300).IsRequired();
        builder.Property(result => result.Method).HasMaxLength(100).IsRequired();
        builder.Property(result => result.PolicyVersion).HasMaxLength(20).IsRequired();
    }
}
