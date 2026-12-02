using Matrimony.Member.Domain.Entities;
using Matrimony.DataLayer.Conventions;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Member.Infrastructure.Persistence.Configurations;

public static class MemberAccountMappingExtensions
{
    public static void MapColumns(this EntityTypeBuilder<MemberAccount> builder)
    {
        builder.Property(member => member.ProfileFor).StoreAsRequiredString();
        builder.Property(member => member.CreationMode).StoreAsRequiredString();
        builder.Property(member => member.MatchmakingPath).StoreAsRequiredString();
        builder.Property(member => member.Status).StoreAsRequiredString(30);
        builder.Property(member => member.MemberType).StoreAsRequiredString(30);
        builder.MapTextColumns();
    }

    private static void MapTextColumns(this EntityTypeBuilder<MemberAccount> builder)
    {
        builder.Property(member => member.MemberNumber).HasMaxLength(40).IsRequired();
        builder.Property(member => member.ClosureReasonCode).HasMaxLength(50);
        builder.Property(member => member.ClosureRemarks).HasMaxLength(500);
        builder.HasIndex(member => member.MatchmakerId);
        builder.HasIndex(member => member.MergedIntoMemberId);
    }
}
