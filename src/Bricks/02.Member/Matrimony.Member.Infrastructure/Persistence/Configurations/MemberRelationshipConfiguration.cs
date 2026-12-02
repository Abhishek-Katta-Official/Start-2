using Matrimony.Member.Domain.Entities;
using Matrimony.DataLayer.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Member.Infrastructure.Persistence.Configurations;

public sealed class MemberRelationshipConfiguration : IEntityTypeConfiguration<MemberRelationship>
{
    public void Configure(EntityTypeBuilder<MemberRelationship> builder)
    {
        builder.ToTable("MemberRelationships", table => table.HasCheckConstraint("CK_MemberRelationships_NotSelf", "[MemberId] <> [RelatedMemberId]"));
        builder.Property(relationship => relationship.RelationshipType).StoreAsRequiredString(30);
        builder.Property(relationship => relationship.Status).StoreAsRequiredString(20);
        builder.HasIndex(relationship => new { relationship.MemberId, relationship.RelatedMemberId }).IsUnique().HasFilter("[Status] IN ('Pending', 'Confirmed') AND [IsDeleted] = 0");
        builder.HasIndex(relationship => relationship.RelatedMemberId);
    }
}
