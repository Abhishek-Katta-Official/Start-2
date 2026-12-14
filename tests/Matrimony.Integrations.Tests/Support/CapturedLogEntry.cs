using Microsoft.Extensions.Logging;

namespace Matrimony.Integrations.Tests.Support;

public sealed record CapturedLogEntry(LogLevel Level, string Message, Exception? Exception);
