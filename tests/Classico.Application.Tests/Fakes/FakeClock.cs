using Classico.Application.Ports;

namespace Classico.Application.Tests.Fakes;

public sealed class FakeClock(DateOnly today) : IClock
{
    public DateOnly Today { get; set; } = today;
}
