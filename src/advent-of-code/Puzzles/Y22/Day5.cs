using Beusink.AdventOfCode.Components;

using System.Text.RegularExpressions;

namespace Beusink.AdventOfCode.Puzzles.Y22;

internal sealed class Day5 : IPuzzle
{
    public PuzzleIdentifier Identifier
        => new(2022, 5, "Supply Stacks");

    public Task<string> SolvePartOne(string[] input, CancellationToken cancellationToken)
    {
        var stacks = LoadStacks(input);

        var moveRegex = new Regex(@"move (\d{1,}) from (\d{1,}) to (\d{1,})");
        var moves = input.Skip(Array.IndexOf(input, string.Empty) + 1).Select(x =>
        {
            var match = moveRegex.Match(x);
            return new { Count = int.Parse(match.Groups[1].Value), From = int.Parse(match.Groups[2].Value), To = int.Parse(match.Groups[3].Value) };
        });

        foreach(var move in moves)
        {
            for(int i=0; i<move.Count; i++)
            {
                var item = stacks[move.From].Pop();
                stacks[move.To].Push(item);
            }
        }

        return Task.FromResult(string.Concat(stacks.Select(x => x.Value.Peek())));
    }

    public Task<string> SolvePartTwo(string[] input, CancellationToken cancellationToken)
    {
        var stacks = LoadStacks(input);

        var moveRegex = new Regex(@"move (\d{1,}) from (\d{1,}) to (\d{1,})");
        var moves = input.Skip(Array.IndexOf(input, string.Empty) + 1).Select(x =>
        {
            var match = moveRegex.Match(x);
            return new { Count = int.Parse(match.Groups[1].Value), From = int.Parse(match.Groups[2].Value), To = int.Parse(match.Groups[3].Value) };
        });

        foreach(var move in moves)
        {
            var itemsToMove = new List<char>();
            for(int i=0; i<move.Count; i++)
            {
                itemsToMove.Insert(0, stacks[move.From].Pop()); // Last item will be on top
            }
            itemsToMove.ForEach(x => stacks[move.To].Push(x));
        }

        return Task.FromResult(string.Concat(stacks.Select(x => x.Value.Peek())));
    }

    private Dictionary<int, Stack<char>> LoadStacks(string[] input)
    {
        // Create stacks
        var stacks = new Dictionary<int, Stack<char>>();
        var stackAmount = (input[0].Length + 1) / 4; // Add virtual space to calculate correctly (last line contains no terminating space). Syntax = '[' + Letter + ']' + space = 4
        for(int i=1; i<=stackAmount; i++)
        {
            stacks.Add(i, new Stack<char>());
        }

        // Read stacks from bottom to top
        var lastCrateLine = Array.IndexOf(input, string.Empty) - 2; // Remove 1 for numbers line
        for(int i=lastCrateLine; i>=0; i--)
        {
            for(int j=1; j<=stackAmount; j++)
            {
                char crate = input[i][((j-1)*4)+1];
                if (!char.IsWhiteSpace(crate))
                {
                    stacks[j].Push(crate);
                }
            }
        }

        return stacks;
    }
}
