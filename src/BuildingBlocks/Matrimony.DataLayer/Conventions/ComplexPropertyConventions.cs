using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.DataLayer.Conventions;

public static class ComplexPropertyConventions
{
    public static ComplexPropertyBuilder<TComplex> UsePlainColumnNames<TComplex>(this ComplexPropertyBuilder<TComplex> builder, int defaultStringLength = 100)
        where TComplex : notnull
    {
        foreach (var property in builder.Metadata.ComplexType.GetProperties())
        {
            property.SetColumnName(property.Name);
            property.SetMaxLength(property.ClrType == typeof(string) ? defaultStringLength : null);
        }
        return builder;
    }
}
