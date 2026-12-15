using Microsoft.Extensions.DependencyInjection;

using System.Reflection;

namespace Beusink.AdventOfCode.Components;

internal static class PuzzleRegistrationExtensions
{
    public static IServiceCollection AddPuzzles(this IServiceCollection services)
    {
        services
            .AddSingleton<PuzzleCatalog>()
            .AddHostedService<PuzzleService>();

        foreach (Type puzzleImplementation in Assembly.GetExecutingAssembly().GetTypes().Where(x => x.IsAssignableTo(typeof(IPuzzle)) && x.IsClass))
        {
            services.AddTransient(typeof(IPuzzle), puzzleImplementation);
        }

        return services;
    }
}
