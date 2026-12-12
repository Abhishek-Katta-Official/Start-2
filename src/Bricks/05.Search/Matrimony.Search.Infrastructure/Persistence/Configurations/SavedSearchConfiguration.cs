using Matrimony.DataLayer.Conventions;
using Matrimony.Search.Domain.Entities;
using Matrimony.Search.Infrastructure.Persistence.Conversions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Search.Infrastructure.Persistence.Configurations;

public sealed class SavedSearchConfiguration : IEntityTypeConfiguration<SavedSearch>
{
    public void Configure(EntityTypeBuilder<SavedSearch> builder)
    {
        builder.ToTable("SavedSearches");
        builder.Property(savedSearch => savedSearch.Status).StoreAsRequiredString();
        builder.Property(savedSearch => savedSearch.Name).HasMaxLength(100).IsRequired();
        builder.Property(savedSearch => savedSearch.Description).HasMaxLength(500);
        builder.HasIndex(savedSearch => new { savedSearch.OwnerUserId, savedSearch.Status });
        ConfigureQuery(builder);
    }

    private static void ConfigureQuery(EntityTypeBuilder<SavedSearch> builder)
    {
        builder.Property(savedSearch => savedSearch.Mode).StoreAsRequiredString(20);
        builder.Property(savedSearch => savedSearch.Sort).StoreAsRequiredString(32);
        builder.Property(savedSearch => savedSearch.AlertFrequency).StoreAsRequiredString(20);
        builder.Property(savedSearch => savedSearch.Filters).StoreAsJsonList();
        builder.Property(savedSearch => savedSearch.KnownCandidateIds).StoreAsJsonList();
        builder.Property(savedSearch => savedSearch.ExcludeContacted).HasDefaultValue(true).HasSentinel(true);
    }
}
