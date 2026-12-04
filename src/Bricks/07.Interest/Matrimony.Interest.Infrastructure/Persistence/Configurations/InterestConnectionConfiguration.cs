using Matrimony.DataLayer.Conventions;
using Matrimony.Interest.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Interest.Infrastructure.Persistence.Configurations;

public sealed class InterestConnectionConfiguration : IEntityTypeConfiguration<InterestConnection>
{
    public void Configure(EntityTypeBuilder<InterestConnection> builder)
    {
        builder.ToTable("InterestConnections");
        builder.Property(connection => connection.Status).StoreAsRequiredString(16);
        builder.Property(connection => connection.ClosureReason).HasMaxLength(500);
        builder.Ignore(connection => connection.IsOpen);
        builder.HasIndex(connection => new { connection.MemberAUserId, connection.MemberBUserId }).IsUnique().HasFilter(InterestStatusSql.OpenConnectionFilter).HasDatabaseName("UX_InterestConnections_OpenPair");
        builder.HasIndex(connection => new { connection.MemberBUserId, connection.Status });
    }
}
