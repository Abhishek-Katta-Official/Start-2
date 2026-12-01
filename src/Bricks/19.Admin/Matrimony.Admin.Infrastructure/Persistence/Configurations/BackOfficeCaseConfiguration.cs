using Matrimony.Admin.Domain.Entities;
using Matrimony.Admin.Domain.Rules;
using Matrimony.DataLayer.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Admin.Infrastructure.Persistence.Configurations;

public sealed class BackOfficeCaseConfiguration : IEntityTypeConfiguration<BackOfficeCase>
{
    public void Configure(EntityTypeBuilder<BackOfficeCase> builder)
    {
        builder.ToTable("BackOfficeCases");
        builder.Property(backOfficeCase => backOfficeCase.Type).StoreAsRequiredString(32);
        builder.Property(backOfficeCase => backOfficeCase.Status).StoreAsRequiredString(16);
        builder.Property(backOfficeCase => backOfficeCase.Summary).HasMaxLength(BackOfficeCaseRules.SummaryMaxLength).IsRequired();
        builder.Property(backOfficeCase => backOfficeCase.Resolution).HasMaxLength(500);
        builder.Property(backOfficeCase => backOfficeCase.Amount).HasPrecision(12, 2);
    }
}
