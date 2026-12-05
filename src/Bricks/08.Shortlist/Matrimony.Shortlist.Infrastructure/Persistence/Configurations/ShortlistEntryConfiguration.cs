using Matrimony.Shortlist.Domain.Entities;
using Matrimony.Shortlist.Domain.Rules;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Shortlist.Infrastructure.Persistence.Configurations;

public sealed class ShortlistEntryConfiguration : IEntityTypeConfiguration<ShortlistEntry>
{
    public void Configure(EntityTypeBuilder<ShortlistEntry> builder)
    {
        builder.ToTable("ShortlistEntries");
        ConfigureColumns(builder);
        builder.HasOne<MemberShortlist>().WithMany().HasForeignKey(entry => entry.ShortlistId).OnDelete(DeleteBehavior.Restrict);
        ConfigureIndexes(builder);
    }

    private static void ConfigureColumns(EntityTypeBuilder<ShortlistEntry> builder)
    {
        builder.Property(entry => entry.Note).HasMaxLength(ShortlistRules.NoteMaxLength);
        builder.Property(entry => entry.Source).HasConversion<string>().HasMaxLength(20);
        builder.Property(entry => entry.Priority).HasConversion<string>().HasMaxLength(20);
        builder.Property(entry => entry.ReviewStatus).HasConversion<string>().HasMaxLength(30);
        builder.Ignore(entry => entry.IsAddedOnBehalf);
    }

    private static void ConfigureIndexes(EntityTypeBuilder<ShortlistEntry> builder)
    {
        builder.HasIndex(entry => new { entry.ShortlistId, entry.CandidateUserId }).IsUnique().HasFilter("[IsDeleted] = 0");
        builder.HasIndex(entry => new { entry.ShortlistId, entry.DisplayOrder });
        builder.HasIndex(entry => new { entry.OwnerUserId, entry.CandidateUserId });
        builder.HasIndex(entry => entry.CandidateUserId);
    }
}
