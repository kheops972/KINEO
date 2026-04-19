using Kineo.Application.Abstractions;

namespace Kineo.Infrastructure.System;

public sealed class SystemDateTimeProvider : IDateTimeProvider
{
    public DateTimeOffset UtcNow => DateTimeOffset.UtcNow;
}
