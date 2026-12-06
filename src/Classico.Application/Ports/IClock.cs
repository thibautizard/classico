namespace Classico.Application.Ports;

public interface IClock
{
    DateOnly Today { get; }
}
