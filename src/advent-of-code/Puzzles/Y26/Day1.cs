using Beusink.AdventOfCode.Components;

namespace Beusink.AdventOfCode.Puzzles.Y26;

internal sealed class Day1 : IPuzzle
{
    public PuzzleIdentifier Identifier
        => new(2026, 1, "Dusty Shed");

    public Task<string> SolvePartOne(string[] input, CancellationToken cancellationToken = default)
    {
        int result = input
            .Select(int.Parse)
            .GroupBy(x => x)
            .Select(x => new { Group = x.Key, Count = x.Count() })
            .OrderByDescending(x => x.Count)
            .Take(3)
            .Select(x => x.Group)
            .Aggregate(1, (x, y) => x * y)
            ;

        return Task.FromResult(result.ToString());
    }

    public Task<string> SolvePartTwo(string[] input, CancellationToken cancellationToken = default)
    {
        int result = input
            .Select(int.Parse)
            .GroupBy(x => x)
            .Select(x => new { Group = x.Key, Count = x.Count() })
            .OrderBy(x => x.Count)
            .Take(3)
            .Select(x => x.Group)
            .Aggregate(1, (x, y) => x * y)
            ;

        return Task.FromResult(result.ToString());
    }
}
