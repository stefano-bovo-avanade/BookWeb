using Serilog;

namespace BookWeb.Registrations;

public static class LoggingRegistration
{
    public static IHostBuilder AddLoggingConfiguration(
    this IHostBuilder hostBuilder)
    {
        return hostBuilder.UseSerilog((context, configuration) =>
        {
            var connectionString =
                context.Configuration["APPLICATIONINSIGHTS_CONNECTION_STRING"];

            configuration
                .ReadFrom.Configuration(context.Configuration)
                .WriteTo.ApplicationInsights(
                    connectionString,
                    TelemetryConverter.Traces);
        });
    }
}