using Matrimony.Member.Domain.Entities;
using Matrimony.DataLayer.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Member.Infrastructure.Persistence.Configurations;

public sealed class MemberStatusHistoryConfiguration : IEntityTypeConfiguration<MemberStatusHistory>
{
    public void Configure(EntityTypeBuilder<MemberStatusHistory> builder)
    {
        builder.ToTable("MemberStatusHistory");
        builder.Property(history => history.PreviousStatus).StoreAsString(30);
        builder.Property(history => history.NewStatus).StoreAsRequiredString(30);
        builder.Property(history => history.ReasonCode).HasMaxLength(50).IsRequired();
        builder.Property(history => history.Remarks).HasMaxLength(500);
        builder.MapRelations();
    }
}
