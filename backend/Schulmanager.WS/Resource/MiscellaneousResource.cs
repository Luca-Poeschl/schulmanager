using Microsoft.EntityFrameworkCore;
using Schulmanager.Core.db;
using Schulmanager.WS.Methods;
using ISystemClock = Schulmanager.WS.Services.ISystemClock;

namespace Schulmanager.WS.Resource;

public static class MiscellaneousResource
{
    private static string _lastUpdate = "";
    
    // Schuljahr + neue Klassen anlegen, falls nicht vorhanden
    public static async Task Middleware(HttpContext context, RequestDelegate next)
    {
        var systemClock = context.RequestServices.GetRequiredService<ISystemClock>();
        var thisSchoolyear = MiscellaneousMethods.GetCurrentSchoolyear(systemClock);
        var nextSchoolyear = MiscellaneousMethods.GetNextSchoolyear(systemClock);
        
        var factory = context.RequestServices.GetRequiredService<IDbContextFactory<SchulmanagerDbContext>>();
        await using var db = await factory.CreateDbContextAsync();
        
        if (_lastUpdate != thisSchoolyear)
        {
            await MiscellaneousMethods.CheckAndCreateSchoolyear(db, thisSchoolyear, nextSchoolyear);
            await MiscellaneousMethods.CheckAndCreateClasses(db, thisSchoolyear, nextSchoolyear);

            await db.SaveChangesAsync();

            _lastUpdate = thisSchoolyear;
        }

        await next(context);
    }
}