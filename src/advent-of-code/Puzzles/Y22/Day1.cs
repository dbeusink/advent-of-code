using Beusink.AdventOfCode.Components;

namespace Beusink.AdventOfCode.Puzzles.Y22;

internal sealed class Day1 : IPuzzle
{
    public PuzzleIdentifier Identifier
        => new(2022, 1, "Calorie Counting");

    public Task<string> SolvePartOne(string[] input, CancellationToken cancellationToken)
    {
        var elfFoodBags = GetElfFoodBags(input);
        var totalCalorieBags = CalculateTotalCalorieBags(elfFoodBags).Max();
        return Task.FromResult(totalCalorieBags.ToString());
    }

    public Task<string> SolvePartTwo(string[] input, CancellationToken cancellationToken)
    {
        var elfFoodBags = GetElfFoodBags(input);
        var totalCaloriesTop3Elfs = CalculateTotalCalorieBags(elfFoodBags)
            .OrderByDescending(x => x)
            .Take(3)
            .Sum();
        return Task.FromResult(totalCaloriesTop3Elfs.ToString());
    }

    private List<List<int>> GetElfFoodBags(ReadOnlySpan<string> input)
    {
        var bags = new List<List<int>>();
        bool newElf = true;
        List<int> currentElf = new();
        foreach(var line in input)
        {
            if (newElf)
            {
                currentElf = new List<int>();
                bags.Add(currentElf);
                newElf = false;
            }

            if (string.IsNullOrEmpty(line))
            {
                newElf = true;
            }
            else
            {
                currentElf!.Add(int.Parse(line));
            }
        }
        return bags;
    }

    private List<int> CalculateTotalCalorieBags(List<List<int>> elfs)
    {
        var result = new List<int>(elfs.Count);
        foreach(var elf in elfs)
        {
            result.Add(elf.Sum());
        }
        return result;
    }
}