using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

using System.Text;

namespace Beusink.AdventOfCode.Components;

internal sealed class PuzzleService(ILogger<PuzzleService> logger, IConfiguration configuration, IOptionsMonitor<ApplicationSettings> applicationSettingsMonitor, PuzzleCatalog puzzleCatalog) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        int? year = int.TryParse(configuration["Year"], out int parsedYear) ? parsedYear : null;
        if (year is null)
        {
            logger.LogInformation("No puzzle(s) specified; listing all puzzles:\r\n{Puzzles}", ListPuzzles(puzzleCatalog.Puzzles));
            return;
        }

        int? day = int.TryParse(configuration["Day"], out int parsedDay) ? parsedDay : null;
        if (day is null)
        {
            foreach (var puzzle in puzzleCatalog.GetPuzzlesByYear(year.Value))
            {
                await SolveAsync(puzzle, stoppingToken);
            }

            return;
        }

        if (puzzleCatalog.TryGetPuzzleByYearAndDay(year.Value, day.Value, out IPuzzle? puzzleMatch))
        {
            await SolveAsync(puzzleMatch, stoppingToken);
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
            string result = await puzzle.SolvePartOne(input, cancellationToken);
            logger.LogInformation("Result part I: {SolveResult}", result);

            logger.LogInformation("Solving part I...");
            string result2 = await puzzle.SolvePartTwo(input, cancellationToken);
            logger.LogInformation("Result part II: {SolveResult}", result2);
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

        List<IGrouping<int, IPuzzle>> groupedPuzzles = [..puzzles.GroupBy(x => x.Identifier.Year)];
        foreach (IGrouping<int, IPuzzle> puzzlesByYear in groupedPuzzles)
        {
            bool isLastYear = groupedPuzzles.IndexOf(puzzlesByYear) == (groupedPuzzles.Count - 1);

            sb.AppendLine($"{(isLastYear ? '└' : '├')}── Year {puzzlesByYear.Key}/");

            List<IPuzzle> puzzlesForThisYear = [..puzzlesByYear];
            foreach (var puzzle in puzzlesByYear)
            {
                bool isLastPuzzle = puzzlesForThisYear.IndexOf(puzzle) == (puzzlesForThisYear.Count - 1);
                sb.AppendLine($"{(isLastYear ? ' ' : '│')}   {(isLastPuzzle ? '└' : '├')} Day {puzzle.Identifier.Day}: {puzzle.Identifier.Title}");
            }
        }

        return sb.ToString();
    }
}
