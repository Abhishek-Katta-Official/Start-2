using Matrimony.DataLayer.Conventions;
using Matrimony.Interest.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Interest.Infrastructure.Persistence.Configurations;

public sealed class InterestStatusChangeConfiguration : IEntityTypeConfiguration<InterestStatusChange>
{
    public void Configure(EntityTypeBuilder<InterestStatusChange> builder)
    {
        builder.ToTable("InterestStatusHistory");
        ConfigureEnums(builder);
        builder.Property(change => change.Reason).HasMaxLength(InterestStatusChange.ReasonMaxLength);
        builder.Property(change => change.CorrelationId).HasMaxLength(64);
        builder.HasIndex(change => new { change.InterestRequestId, change.ChangedOn });
    }

    private static void ConfigureEnums(EntityTypeBuilder<InterestStatusChange> builder)
    {
        builder.Property(change => change.PreviousStatus).StoreAsString(24);
        builder.Property(change => change.NewStatus).StoreAsRequiredString(24);
        builder.Property(change => change.Source).StoreAsString(16);
    }
}
