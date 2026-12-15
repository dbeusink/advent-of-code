using Beusink.AdventOfCode.Components;

using System.Text.RegularExpressions;

namespace Beusink.AdventOfCode.Puzzles.Y22;

internal sealed class Day4 : IPuzzle
{
    public PuzzleIdentifier Identifier
        => new(2022, 4, "Camp Cleanup");

    public Task<string> SolvePartOne(string[] input, CancellationToken cancellationToken)
    {
        var result = input.Count(x =>
            {
                var match = Regex.Match(x, @"(\d{1,})-(\d{1,}),(\d{1,})-(\d{1,})");
                var elfA = new { Start = int.Parse(match.Groups[1].Value), End = int.Parse(match.Groups[2].Value) };
                var elfB = new { Start = int.Parse(match.Groups[3].Value), End = int.Parse(match.Groups[4].Value) };
                return (elfB.Start >= elfA.Start && elfB.End <= elfA.End) || (elfA.Start >= elfB.Start && elfA.End <= elfB.End);
            });

        return Task.FromResult(result.ToString());
    }

    public Task<string> SolvePartTwo(string[] input, CancellationToken cancellationToken)
    {
        var result = input.Count(x =>
            {
                var match = Regex.Match(x, @"(\d{1,})-(\d{1,}),(\d{1,})-(\d{1,})");
                int startA = int.Parse(match.Groups[1].Value);
                int endA = int.Parse(match.Groups[2].Value);
                int startB = int.Parse(match.Groups[3].Value);
                int endB = int.Parse(match.Groups[4].Value);

                var elfA = Enumerable.Range(startA, endA - startA + 1);
                var elfB = Enumerable.Range(startB, endB - startB + 1);
                return elfA.Intersect(elfB).Any();
            });

        return Task.FromResult(result.ToString());
    }
}
