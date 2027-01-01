namespace Schulmanager.WS.Services;

public class SystemClockCustom(DateTime now) : ISystemClock
{
    public DateTime Now { get; } = now;
}