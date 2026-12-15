namespace Beusink.AdventOfCode;

internal sealed record ApplicationSettings
{
    public required string PuzzleInputDirectory { get; init; }

    public bool EnableVisualizations { get; init; }

    public bool RunLastPuzzleWhenMissingArguments { get; init; }

    public bool AutomaticallyShutdownApplication { get; init; }
}
