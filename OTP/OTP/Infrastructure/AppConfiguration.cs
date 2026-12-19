using Microsoft.Extensions.Configuration;

namespace OTP.Infrastructure;

public static class AppConfiguration
{
    private static readonly Lazy<IConfiguration> Configuration = new(() =>
        new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false)
            .Build());

    public static IConfiguration Load() => Configuration.Value;
}
