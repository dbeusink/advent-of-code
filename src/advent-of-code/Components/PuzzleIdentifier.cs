namespace Beusink.AdventOfCode.Components;

internal record struct PuzzleIdentifier(int Year, int Day, string Title)
{
    public override readonly string ToString()
    {
        return $"Year {Year}, Day {Day}: {Title}";
    }
}