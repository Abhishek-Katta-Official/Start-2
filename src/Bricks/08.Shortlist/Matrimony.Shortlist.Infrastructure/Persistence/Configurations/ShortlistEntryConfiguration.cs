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
        builder.Property(entry => entry.Note).HasMaxLength(ShortlistRules.NoteMaxLength);
        builder.Ignore(entry => entry.IsAddedOnBehalf);
        builder.HasIndex(entry => new { entry.OwnerUserId, entry.CandidateUserId });
    }
}
