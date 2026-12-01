using Matrimony.DataLayer.Conventions;
using Matrimony.Identity.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Identity.Infrastructure.Persistence.Configurations;

public sealed class UserSessionConfiguration : IEntityTypeConfiguration<UserSession>
{
    public void Configure(EntityTypeBuilder<UserSession> builder)
    {
        builder.ToTable("UserSessions");
        MapColumns(builder);
        builder.HasIndex(session => session.UserId);
    }

    private static void MapColumns(EntityTypeBuilder<UserSession> builder)
    {
        builder.Property(session => session.DeviceType).StoreAsRequiredString(16);
        builder.Property(session => session.DeviceName).HasMaxLength(150);
        builder.Property(session => session.IpAddress).HasMaxLength(64);
        builder.Property(session => session.UserAgent).HasMaxLength(500);
        builder.Property(session => session.RevocationReason).HasMaxLength(100);
    }
}
