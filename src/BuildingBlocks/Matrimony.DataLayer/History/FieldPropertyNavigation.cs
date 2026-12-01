using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace Matrimony.DataLayer.History;

public static class FieldPropertyNavigation
{
    public static PropertyEntry FindFieldProperty(this EntityEntry entry, string field)
    {
        var parts = field.Split('.');
        if (parts.Length == 1)
        {
            return entry.Property(field);
        }

        var complex = parts[1..^1].Aggregate(entry.ComplexProperty(parts[0]), (current, part) => current.ComplexProperty(part));
        return complex.Property(parts[^1]);
    }
}
