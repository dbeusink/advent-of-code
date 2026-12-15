using Beusink.AdventOfCode.Components;

namespace Beusink.AdventOfCode.Puzzles.Y26;

internal sealed class Day2 : IPuzzle
{
    public PuzzleIdentifier Identifier
        => new(2026, 2, "Fulminating Farmland");

    public Task<string> SolvePartOne(string[] input, CancellationToken cancellationToken = default)
    {
        var model = new WaypointModel();
        foreach(char waypoint in input[0])
        {
            model.MoveNext(waypoint);
        }

        return Task.FromResult(model.DistanceTravelled.ToString());
    }

    public Task<string> SolvePartTwo(string[] input, CancellationToken cancellationToken = default)
    {
        Dictionary<char, int> storage = input[0]
            .GroupBy(x => x)
            .ToDictionary(x => x.Key, x => x.Count())
            ;

        var model = new WaypointModel();
        while(storage.Count > 0)
        {
            model.MoveLongestDistancePossible(storage);
        }

        return Task.FromResult(model.DistanceTravelled.ToString());
    }

    private class WaypointModel
    {
        private static readonly char[] s_waypointPattern = ['r', 'o', 'y', 'g', 'b', 'v'];

        private char _cursor = 'r';

        public int DistanceTravelled { get; private set; } = 0;

        public void MoveNext(char target)
        {
            int distance = CalculateDistance(target);

            _cursor = target;
            DistanceTravelled += distance;
        }

        public void MoveLongestDistancePossible(Dictionary<char, int> storage)
        {
            var candidate = storage.Keys
                .Select(x => new { Waypoint = x, Distance = CalculateDistance(x) })
                .OrderByDescending(x => x.Distance)
                .First();

            _cursor = candidate.Waypoint;
            DistanceTravelled += candidate.Distance;

            storage[candidate.Waypoint]--;
            if (storage[candidate.Waypoint] <= 0)
            {
                storage.Remove(candidate.Waypoint);
            }
        }

        private int CalculateDistance(char target)
        {
            int indexOfTarget = s_waypointPattern.IndexOf(target);
            int distance = indexOfTarget - s_waypointPattern.IndexOf(_cursor);

            if (distance <= 0)
            {
                distance += s_waypointPattern.Length;
            }

            return distance;
        }
    }
}