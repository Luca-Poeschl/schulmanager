namespace Schulmanager.WS.Services;

public interface ISystemClock
{
    DateTime Now { get; }
}