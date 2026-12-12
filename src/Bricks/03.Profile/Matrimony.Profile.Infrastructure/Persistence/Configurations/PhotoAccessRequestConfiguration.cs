using Matrimony.DataLayer.Conventions;
using Matrimony.Profile.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Profile.Infrastructure.Persistence.Configurations;

public sealed class PhotoAccessRequestConfiguration : IEntityTypeConfiguration<PhotoAccessRequest>
{
    public void Configure(EntityTypeBuilder<PhotoAccessRequest> builder)
    {
        builder.ToTable("PhotoAccessRequests");
        builder.Property(request => request.Status).StoreAsRequiredString(20);
        builder.HasIndex(request => new { request.OwnerUserId, request.RequesterUserId }).IsUnique().HasDatabaseName("UX_PhotoAccessRequests_OpenPair").HasFilter("[Status] IN (N'Pending', N'Approved') AND [IsDeleted] = 0");
        builder.HasIndex(request => new { request.RequesterUserId, request.RequestedOn });
        builder.HasIndex(request => new { request.OwnerUserId, request.Status });
    }
}
