namespace Beusink.AdventOfCode.Components;

internal interface IPuzzle
{
    public PuzzleIdentifier Identifier { get; }
    public Task<string> SolvePartOne(string[] input, CancellationToken cancellationToken = default);
    public Task<string> SolvePartTwo(string[] input, CancellationToken cancellationToken = default);
}
