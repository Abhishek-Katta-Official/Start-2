using Matrimony.Member.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Member.Infrastructure.Persistence.Configurations;

public sealed class MemberAccountConfiguration : IEntityTypeConfiguration<MemberAccount>
{
    public void Configure(EntityTypeBuilder<MemberAccount> builder)
    {
        builder.ToTable("MemberAccounts");

        builder.HasIndex(member => member.UserId).IsUnique();
        builder.HasIndex(member => member.MatchmakerId);
        builder.Property(member => member.ProfileFor).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(member => member.CreationMode).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(member => member.MatchmakingPath).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(member => member.Status).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.HasIndex(member => member.Status);
    }
}
