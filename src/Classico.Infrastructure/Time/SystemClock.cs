using Classico.Application.Ports;

namespace Classico.Infrastructure.Time;

public sealed class SystemClock : IClock
{
    private static readonly TimeZoneInfo Paris = TimeZoneInfo.FindSystemTimeZoneById(
        "Europe/Paris"
    );
    private readonly TimeProvider _timeProvider;

    public SystemClock(TimeProvider timeProvider)
    {
        _timeProvider = timeProvider;
    }

    public DateOnly Today
    {
        get
        {
            var nowInParis = TimeZoneInfo.ConvertTime(_timeProvider.GetUtcNow(), Paris);
            return DateOnly.FromDateTime(nowInParis.DateTime);
        }
    }
}
