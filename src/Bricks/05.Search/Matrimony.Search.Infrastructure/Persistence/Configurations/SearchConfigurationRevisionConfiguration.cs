using Matrimony.DataLayer.Conventions;
using Matrimony.Search.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Search.Infrastructure.Persistence.Configurations;

public sealed class SearchConfigurationRevisionConfiguration : IEntityTypeConfiguration<SearchConfigurationRevision>
{
    public void Configure(EntityTypeBuilder<SearchConfigurationRevision> builder)
    {
        builder.ToTable("SearchConfigurationRevisions");
        builder.Property(revision => revision.Scope).StoreAsRequiredString(20);
        builder.HasIndex(revision => new { revision.Scope, revision.ScopeId, revision.RevisionNumber }).IsUnique();
    }
}
