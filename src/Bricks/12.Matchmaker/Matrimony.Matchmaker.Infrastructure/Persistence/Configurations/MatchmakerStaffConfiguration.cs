using Matrimony.Matchmaker.Domain.Entities;
using Matrimony.Matchmaker.Infrastructure.Persistence.Seeds;
using Matrimony.DataLayer.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Matchmaker.Infrastructure.Persistence.Configurations;

public sealed class MatchmakerStaffConfiguration : IEntityTypeConfiguration<MatchmakerStaff>
{
    public void Configure(EntityTypeBuilder<MatchmakerStaff> builder)
    {
        builder.ToTable("MatchmakerStaff");
        builder.Property(entity => entity.Status).StoreAsRequiredString();
        builder.HasIndex(entity => entity.Status);
        builder.Ignore(entity => entity.IsActive).Ignore(entity => entity.IsServing);
        builder.MapMatchmakerStaffColumns();
        builder.HasData(MatchmakerStaffSeed.Create());
    }
}
