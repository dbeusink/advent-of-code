using Beusink.AdventOfCode.Components;

namespace Beusink.AdventOfCode.Puzzles.Y22;

internal sealed class Day6 : IPuzzle
{
    public PuzzleIdentifier Identifier
        => new(2022, 6, "Tuning Trouble");

    public Task<string> SolvePartOne(string[] input, CancellationToken cancellationToken)
    {
        return Task.FromResult(GetFirstStartOfDistinctSequence(input, 4).ToString());
    }

    public Task<string> SolvePartTwo(string[] input, CancellationToken cancellationToken)
    {
        return Task.FromResult(GetFirstStartOfDistinctSequence(input, 14).ToString());
    }

    private int GetFirstStartOfDistinctSequence(ReadOnlySpan<string> input, int sequenceSize)
    {
        var message = input[0];
        int currentPos = 0;
        while(currentPos < message.Length - sequenceSize)
        {
            if(message[currentPos..(currentPos+sequenceSize)].Distinct().Count() == sequenceSize)
            {
                break;
            }
            currentPos++;
        }

        return currentPos + sequenceSize;
    }
}
