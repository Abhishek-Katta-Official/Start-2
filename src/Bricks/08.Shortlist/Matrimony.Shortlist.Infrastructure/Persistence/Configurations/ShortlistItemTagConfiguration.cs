using Matrimony.Shortlist.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Shortlist.Infrastructure.Persistence.Configurations;

public sealed class ShortlistItemTagConfiguration : IEntityTypeConfiguration<ShortlistItemTag>
{
    public void Configure(EntityTypeBuilder<ShortlistItemTag> builder)
    {
        builder.ToTable("ShortlistItemTags");
        builder.HasOne<ShortlistEntry>().WithMany().HasForeignKey(assignment => assignment.ShortlistEntryId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<ShortlistTag>().WithMany().HasForeignKey(assignment => assignment.TagId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(assignment => new { assignment.ShortlistEntryId, assignment.TagId }).IsUnique().HasFilter("[IsDeleted] = 0");
        builder.HasIndex(assignment => assignment.OwnerUserId);
    }
}
