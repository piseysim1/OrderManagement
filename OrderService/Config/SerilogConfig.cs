using Serilog;
using Serilog.Sinks.OpenTelemetry;
namespace OrderService.Config
{
    public static class SerilogConfig
    {
        public static void ConfigureSerilog(WebApplicationBuilder builder)
        {
            var logPath = System.IO.Path.Combine(AppContext.BaseDirectory, "logs", "log.txt" );
            var logDirectory = System.IO.Path.GetDirectoryName(logPath);
            if (!string.IsNullOrWhiteSpace(logDirectory))
            {
                Directory.CreateDirectory(logDirectory);
            }
            var otlpEndPoint = builder.Configuration["OpenTelemetry:Endpoint"] ?? "http://localhost:4317";

            Log.Logger = new LoggerConfiguration()
                .MinimumLevel.Information()
                .MinimumLevel.Override("Microsoft", Serilog.Events.LogEventLevel.Warning)
                .MinimumLevel.Override("Microsoft.AspNetCore", Serilog.Events.LogEventLevel.Warning)
                .MinimumLevel.Override("Microsoft.EntityFrameworkCore", Serilog.Events.LogEventLevel.Warning)
                .MinimumLevel.Override("Microsoft.AspNetCore.Server.Kestrel", Serilog.Events.LogEventLevel.Error)
                .MinimumLevel.Override("LuckyPennySoftware.AutoMapper.License", Serilog.Events.LogEventLevel.Error)
                .Enrich.FromLogContext()
                .WriteTo.Console()
                .WriteTo.File(
                    logPath,
                    rollingInterval: RollingInterval.Day,
                    rollOnFileSizeLimit: true,
                    fileSizeLimitBytes: 20 * 1024 * 1024
                )
                .WriteTo.OpenTelemetry(options =>
                {
                    options.Endpoint = otlpEndPoint;
                    options.Protocol = OtlpProtocol.Grpc;
                })
                .CreateLogger();

            builder.Logging.ClearProviders();
            builder.Logging.AddSerilog(Log.Logger);
        }
    }



}
