using Serilog;
using Serilog.Events;

namespace Hospital.Observability.Logging;

public static class SerilogBootstrapper
{
    public static ILogger CreateBootstrapLogger()
    {
        return new LoggerConfiguration()
            .MinimumLevel.Override("Microsoft", LogEventLevel.Information)
            .Enrich.FromLogContext()
            .Enrich.WithMachineName()
            .Enrich.WithProcessId()
            .Enrich.WithThreadId()
            .WriteTo.Console()
            .WriteTo.File("logs/bootstrap-.log", rollingInterval: RollingInterval.Day)
            .CreateLogger();
    }
}
