using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Matrimony.Search.Infrastructure.Persistence.Conversions;

public sealed class JsonListConverter<TValue>() : ValueConverter<List<TValue>, string>(
    values => SearchJson.Write(values),
    json => SearchJson.Read<TValue>(json));
