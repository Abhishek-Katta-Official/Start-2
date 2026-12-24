using Matrimony.DataLayer.Conventions;
using Matrimony.Matchmaker.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Matchmaker.Infrastructure.Persistence.Configurations;

public sealed class MatchmakerDelegationConfiguration : IEntityTypeConfiguration<MatchmakerDelegation>
{
    private const string ActiveFilter = "[IsDeleted] = 0 AND [Status] = 'Active'";

    public void Configure(EntityTypeBuilder<MatchmakerDelegation> builder)
    {
        builder.ToTable("MatchmakerDelegations");
        ConfigureColumns(builder);
        ConfigureIndexes(builder);
    }

    private static void ConfigureColumns(EntityTypeBuilder<MatchmakerDelegation> builder)
    {
        builder.Property(delegation => delegation.Status).StoreAsRequiredString();
        builder.Property(delegation => delegation.Method).StoreAsRequiredString();
        builder.Property(delegation => delegation.Actions).HasMaxLength(200).IsRequired();
        builder.Property(delegation => delegation.Note).HasMaxLength(500);
    }

    private static void ConfigureIndexes(EntityTypeBuilder<MatchmakerDelegation> builder)
    {
        builder.HasIndex(delegation => delegation.MemberUserId).IsUnique().HasFilter(ActiveFilter).HasDatabaseName("IX_MatchmakerDelegations_ActiveMember");
        builder.HasIndex(delegation => new { delegation.MemberUserId, delegation.GrantedOn });
        builder.HasIndex(delegation => new { delegation.Status, delegation.ExpiresOn });
    }
}
