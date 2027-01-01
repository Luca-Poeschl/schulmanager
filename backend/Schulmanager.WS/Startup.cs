using Microsoft.EntityFrameworkCore;
using Schulmanager.Core.db;
using Schulmanager.WS.Services;

namespace Schulmanager.WS;
public class Startup
{
    public void ConfigureServices(IServiceCollection services)
    {
        DotNetEnv.Env.Load();

        var connectionString = $"Server=phpmyadmin.dockertrfi.dvs-plattling.de;Database=db_schulmanager;" +
                               $"User ID={DotNetEnv.Env.GetString("DB_USER")};Password={DotNetEnv.Env.GetString("DB_PASSWORD")};";
        
        var serverVersion = new MariaDbServerVersion(ServerVersion.AutoDetect(connectionString));
        
        services.AddDbContextFactory<SchulmanagerDbContext>(
            dbContextOptions => dbContextOptions
                .UseMySql(connectionString, serverVersion)
                .LogTo(Console.WriteLine, LogLevel.Information)
                .EnableSensitiveDataLogging()
                .EnableDetailedErrors()
        );

        // Zentrales Datum für Testen vergangener Jahre z. B.
        // services.AddSingleton<ISystemClock>(new SystemClockCustom(new DateTime(2025,12,1)));
        services.AddSingleton<ISystemClock, SystemClockNow>();
    }
}