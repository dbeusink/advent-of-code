using Beusink.AdventOfCode.Components;

namespace Beusink.AdventOfCode.Puzzles.Y22;

internal sealed class Day3 : IPuzzle
{
    public PuzzleIdentifier Identifier
        => new(2022, 3, "Rucksack Reorganization");

    public Task<string> SolvePartOne(string[] input, CancellationToken cancellationToken)
    {
        var result = input.Select(x =>
        {
            var a = x[..(x.Length / 2)].ToCharArray();
            var b = x[(x.Length / 2)..].ToCharArray();
            return a.Intersect(b).Single();
        })
        .Sum(x => GetItemPriority(x));

        return Task.FromResult(result.ToString());
    }

    public Task<string> SolvePartTwo(string[] input, CancellationToken cancellationToken)
    {
        var result = input.Select((x, i) => new { Index = i, Value = x })
            .GroupBy(x => x.Index / 3)
            .Select(x =>
            {
                var items = x.Select(x => x.Value.ToArray()).ToArray();
                return items[0].Intersect(items[1]).Intersect(items[2]).Single();
            })
            .Sum(x => GetItemPriority(x));

        return Task.FromResult(result.ToString());
    }

    public static int GetItemPriority(char item)
    {
        if (item >= 'a' && item <= 'z')
        {
            return (short)item - (short)'a' + 1;
        }
        else if (item >= 'A' && item <= 'Z')
        {
            return (short)item - (short)'A' + 27;
        }

        throw new InvalidOperationException($"Could not get item priority for item {item}");
    }
}
