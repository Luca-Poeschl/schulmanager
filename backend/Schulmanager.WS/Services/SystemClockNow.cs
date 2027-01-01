namespace Schulmanager.WS.Services;

public class SystemClockNow :  ISystemClock
{
    public DateTime Now =>  DateTime.Now;

    public SystemClockNow()
    { }
}