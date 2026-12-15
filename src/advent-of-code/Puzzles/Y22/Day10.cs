using Beusink.AdventOfCode.Components;

namespace Beusink.AdventOfCode.Puzzles.Y22;

internal sealed class Day10 : IPuzzle
{
    public PuzzleIdentifier Identifier
        => new(2022, 10, "Cathode-Ray Tube");

    public Task<string> SolvePartOne(string[] input, CancellationToken cancellationToken)
    {
        var cycles = GetCycles(input);
        var clockCyclesToInspect = new List<int>() { 20, 60, 100, 140, 180, 220 };
        var signalStrength = cycles.Select((x, i) => new { Cycle = i + 1, Register = x })
            .Where(x => clockCyclesToInspect.Contains(x.Cycle))
            .Sum(x => x.Cycle * x.Register);

        return Task.FromResult(signalStrength.ToString());
    }

    public Task<string> SolvePartTwo(string[] input, CancellationToken cancellationToken)
    {
        var cycles = GetCycles(input);

        var displayCol = 0;
        var displayRow = 0;
        foreach (var cycle in cycles)
        {
            if (displayCol >= cycle - 1 && displayCol <= cycle + 1)
            {
                Console.Write('#');
            }
            else
            {
                Console.Write('.');
            }

            if (displayCol == 39)
            {
                displayCol = 0;
                displayRow++;
                Console.WriteLine();
            }
            else
            {
                displayCol++;
            }
        }

        return Task.FromResult("LOOK UP :)");
    }

    private List<int> GetCycles(ReadOnlySpan<string> input)
    {
        var x = 1;
        var cycles = new List<int>(input.Length) { x };

        foreach (var instruction in input)
        {
            if (instruction == "noop")
            {
                cycles.Add(x);
            }
            else
            {
                var addition = int.Parse(instruction[5..]);
                cycles.Add(x);
                cycles.Add(x += addition);
            }
        }

        return cycles;
    }
}
