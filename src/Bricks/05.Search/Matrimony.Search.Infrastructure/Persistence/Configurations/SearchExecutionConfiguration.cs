using Matrimony.DataLayer.Conventions;
using Matrimony.Search.Domain.Entities;
using Matrimony.Search.Infrastructure.Persistence.Conversions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Search.Infrastructure.Persistence.Configurations;

public sealed class SearchExecutionConfiguration : IEntityTypeConfiguration<SearchExecution>
{
    public void Configure(EntityTypeBuilder<SearchExecution> builder)
    {
        builder.ToTable("SearchExecutions");
        builder.HasIndex(execution => new { execution.MemberUserId, execution.ExecutedOn });
        builder.HasIndex(execution => new { execution.RequestedByUserId, execution.ExecutedOn });
        builder.Property(execution => execution.ConfigurationVersion).HasMaxLength(60).IsRequired();
        builder.Property(execution => execution.Filters).StoreAsJsonList();
        ConfigureEnums(builder);
    }

    private static void ConfigureEnums(EntityTypeBuilder<SearchExecution> builder)
    {
        builder.Property(execution => execution.ActorKind).StoreAsRequiredString(20);
        builder.Property(execution => execution.Mode).StoreAsRequiredString(20);
        builder.Property(execution => execution.Source).StoreAsRequiredString(20);
        builder.Property(execution => execution.Sort).StoreAsRequiredString(32);
        builder.Property(execution => execution.Status).StoreAsRequiredString(20);
    }
}
