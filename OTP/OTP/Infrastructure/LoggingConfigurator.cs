using Microsoft.Extensions.Logging;
using Serilog;
using Serilog.Extensions.Logging;

namespace OTP.Infrastructure;

public static class LoggingConfigurator
{
    public static ILoggerFactory Configure()
    {
        Log.Logger = new LoggerConfiguration()
            .ReadFrom.Configuration(AppConfiguration.Load())
            .CreateLogger();

        return new SerilogLoggerFactory(Log.Logger);
    }
}
