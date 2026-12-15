using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Security.Cryptography;

namespace Beusink.AdventOfCode.Components;

internal class PuzzleCatalog(IEnumerable<IPuzzle> puzzles)
{
    public ImmutableList<IPuzzle> Puzzles { get; } = [.. puzzles];

    public bool TryGetPuzzleByYearAndDay(int year, int day, [NotNullWhen(true)] out IPuzzle? puzzle)
    {
        puzzle = Puzzles.FirstOrDefault(x => x.Identifier.Year == year && x.Identifier.Day == day);
        return puzzle is not default(IPuzzle);
    }

    public IEnumerable<IPuzzle> GetPuzzlesByYear(int year)
    {
        return Puzzles.Where(x => x.Identifier.Year == year).OrderBy(x => x.Identifier.Day);
    }

    public IPuzzle? GetLast()
    {
        return Puzzles
            .OrderByDescending(x => x.Identifier.Year)
            .ThenByDescending(x => x.Identifier.Day)
            .FirstOrDefault()
            ;
    }
}
