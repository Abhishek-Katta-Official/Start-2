using Matrimony.Shortlist.Domain.Entities;
using Matrimony.Shortlist.Domain.Rules;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Shortlist.Infrastructure.Persistence.Configurations;

public sealed class ShortlistNoteConfiguration : IEntityTypeConfiguration<ShortlistNote>
{
    public void Configure(EntityTypeBuilder<ShortlistNote> builder)
    {
        builder.ToTable("ShortlistNotes");
        builder.Property(note => note.Text).HasMaxLength(ShortlistNoteRules.StorageMaxLength).IsRequired();
        builder.HasOne<ShortlistEntry>().WithMany().HasForeignKey(note => note.ShortlistEntryId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(note => new { note.ShortlistEntryId, note.WrittenOn });
        builder.HasIndex(note => note.OwnerUserId);
    }
}
