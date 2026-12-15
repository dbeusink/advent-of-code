using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

using System.Diagnostics;
using System.Text;

namespace Beusink.AdventOfCode.Components;

internal sealed class PuzzleService(ILogger<PuzzleService> logger, IConfiguration configuration, IOptionsMonitor<ApplicationSettings> applicationSettingsMonitor, PuzzleCatalog puzzleCatalog, IHostApplicationLifetime hostApplicationLifetime) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await RunSolver(stoppingToken);

        if (applicationSettingsMonitor.CurrentValue.AutomaticallyShutdownApplication)
        {
            hostApplicationLifetime.StopApplication();
        }
    }

    private async Task RunSolver(CancellationToken cancellationToken)
    {
        logger.LogInformation("Available puzzles:\r\n{Puzzles}", ListPuzzles(puzzleCatalog.Puzzles));

        int? year = int.TryParse(configuration["Year"], out int parsedYear) ? parsedYear : null;
        if (year is null)
        {
            if (!applicationSettingsMonitor.CurrentValue.RunLastPuzzleWhenMissingArguments)
            {
                return;
            }

            var lastPuzzle = puzzleCatalog.GetLast();
            if (lastPuzzle is not null)
            {
                logger.LogInformation("Solving last.");
                await SolveAsync(lastPuzzle, cancellationToken);
            }
            return;
        }

        int? day = int.TryParse(configuration["Day"], out int parsedDay) ? parsedDay : null;
        if (day is null)
        {
            foreach (var puzzle in puzzleCatalog.GetPuzzlesByYear(year.Value))
            {
                await SolveAsync(puzzle, cancellationToken);
            }

            return;
        }

        if (puzzleCatalog.TryGetPuzzleByYearAndDay(year.Value, day.Value, out IPuzzle? puzzleMatch))
        {
            await SolveAsync(puzzleMatch, cancellationToken);
        }
    }

    private async Task SolveAsync(IPuzzle puzzle, CancellationToken cancellationToken)
    {
        try
        {
            logger.LogInformation("Solving {PuzzleIdentifier}.",
                puzzle.Identifier);

            string[] input = await LoadInputAsync(puzzle.Identifier, cancellationToken);
            logger.LogInformation("Loaded {LineCOount} lines of puzzle input for puzzle {PuzzleIdentifier}.",
                input.Length, puzzle.Identifier);

            logger.LogInformation("Solving part I...");
            try
            {
                long t = Stopwatch.GetTimestamp();
                string result = await puzzle.SolvePartOne(input, cancellationToken);
                TimeSpan duration = Stopwatch.GetElapsedTime(t);
                logger.LogInformation("Result part I ({Duration} ms): {SolveResult}",
                    duration.TotalMilliseconds, result);
            }
            catch (NotImplementedException)
            {
                logger.LogWarning("Part I is not implemented yet!");
            }

            logger.LogInformation("Solving part II...");
            try
            {
                long t = Stopwatch.GetTimestamp();
                string result2 = await puzzle.SolvePartTwo(input, cancellationToken);
                TimeSpan duration = Stopwatch.GetElapsedTime(t);
                logger.LogInformation("Result part II ({Duration} ms): {SolveResult}",
                    duration.TotalMilliseconds, result2);
            }
            catch (NotImplementedException)
            {
                logger.LogWarning("Part II is not implemented yet!");
            }
        }
        catch (TaskCanceledException)
        {
            logger.LogError("Solving of puzzle {PuzzleIdentifier} was cancelled.",
                puzzle.Identifier);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Exception during solving of puzzle {PuzzleIdentifier}.",
                puzzle.Identifier);
        }
    }

    private async Task<string[]> LoadInputAsync(PuzzleIdentifier identifier, CancellationToken cancellationToken)
    {
        return await File.ReadAllLinesAsync(Path.Combine(applicationSettingsMonitor.CurrentValue.PuzzleInputDirectory, $"{ identifier.Year}", $"Day{identifier.Day}.txt"), cancellationToken);
    }

    private static string ListPuzzles(IEnumerable<IPuzzle> puzzles)
    {
        StringBuilder sb = new();
        sb.AppendLine("Puzzles/");

        List<IGrouping<int, IPuzzle>> groupedPuzzles = [..puzzles.GroupBy(x => x.Identifier.Year).OrderBy(x => x.Key)];
        foreach (IGrouping<int, IPuzzle> puzzlesByYear in groupedPuzzles)
        {
            bool isLastYear = groupedPuzzles.IndexOf(puzzlesByYear) == (groupedPuzzles.Count - 1);

            sb.AppendLine($"{(isLastYear ? '└' : '├')}── Year {puzzlesByYear.Key}/");

            List<IPuzzle> puzzlesForThisYear = [..puzzlesByYear.OrderBy(x => x.Identifier.Day)];
            foreach (var puzzle in puzzlesForThisYear)
            {
                bool isLastPuzzle = puzzlesForThisYear.IndexOf(puzzle) == (puzzlesForThisYear.Count - 1);
                sb.AppendLine($"{(isLastYear ? ' ' : '│')}   {(isLastPuzzle ? '└' : '├')} Day {puzzle.Identifier.Day:00}: {puzzle.Identifier.Title}");
            }
        }

        return sb.ToString();
    }
}
