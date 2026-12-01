using Matrimony.Member.Domain.Entities;
using Matrimony.DataLayer.Conventions;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Member.Infrastructure.Persistence.Configurations;

public static class MemberAccountMappingExtensions
{
    public static void MapEnumColumns(this EntityTypeBuilder<MemberAccount> builder)
    {
        builder.Property(member => member.ProfileFor).StoreAsRequiredString();
        builder.Property(member => member.CreationMode).StoreAsRequiredString();
        builder.Property(member => member.MatchmakingPath).StoreAsRequiredString();
        builder.Property(member => member.Status).StoreAsRequiredString();
    }
}
