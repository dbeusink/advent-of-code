using Beusink.AdventOfCode;
using Beusink.AdventOfCode.Components;

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

using Serilog;

Log.Logger = new LoggerConfiguration()
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .CreateLogger();

try
{
    Log.Information("Starting Advent of Code host");

    HostApplicationBuilder builder = Host.CreateApplicationBuilder(args);

    builder.Services
        .Configure<ApplicationSettings>(builder.Configuration.GetSection("Application"))
        .AddSerilog()
        .AddPuzzles()
        ;

    IHost app = builder.Build();
    await app.RunAsync();

    return 0;
}
catch (Exception ex)
{
    Log.Fatal(ex, "Host terminated unexpectedly");
    return 1;
}
finally
{
    await Log.CloseAndFlushAsync();
}