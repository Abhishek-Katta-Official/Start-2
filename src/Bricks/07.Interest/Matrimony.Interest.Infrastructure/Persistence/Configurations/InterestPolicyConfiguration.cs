using Matrimony.DataLayer.Conventions;
using Matrimony.Interest.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Interest.Infrastructure.Persistence.Configurations;

public sealed class InterestPolicyConfiguration : IEntityTypeConfiguration<InterestPolicy>
{
    public void Configure(EntityTypeBuilder<InterestPolicy> builder)
    {
        builder.ToTable("InterestPolicies");
        builder.Property(policy => policy.Scope).StoreAsRequiredString(16);
        builder.Property(policy => policy.Status).StoreAsRequiredString(16);
        builder.Property(policy => policy.Notes).HasMaxLength(InterestPolicy.NotesMaxLength);
        builder.ComplexProperty(policy => policy.Settings);
        ConfigureIndexes(builder);
    }

    private static void ConfigureIndexes(EntityTypeBuilder<InterestPolicy> builder)
    {
        builder.HasIndex(policy => new { policy.Scope, policy.ScopeId, policy.Version }).IsUnique();
        builder.HasIndex(policy => new { policy.Scope, policy.ScopeId, policy.Status });
    }
}
