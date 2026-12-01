using Matrimony.Matching.Domain.Entities;
using Matrimony.Matching.Domain.Scoring;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Matching.Infrastructure.Persistence.Configurations;

public sealed class MatchScoringSettingsConfiguration : IEntityTypeConfiguration<MatchScoringSettings>
{
    public void Configure(EntityTypeBuilder<MatchScoringSettings> builder)
    {
        builder.ToTable("MatchScoringSettings");
        builder.ComplexProperty(settings => settings.Weights, NameWeightColumns);
    }

    private static void NameWeightColumns(ComplexPropertyBuilder<MatchWeights> weights)
    {
        foreach (var property in weights.Metadata.ComplexType.GetProperties())
        {
            property.SetColumnName($"{property.Name}Weight");
        }
    }
}
