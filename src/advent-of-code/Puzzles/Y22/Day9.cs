using Beusink.AdventOfCode.Components;

using System.Numerics;

namespace Beusink.AdventOfCode.Puzzles.Y22;

internal sealed class Day9 : IPuzzle
{
    public PuzzleIdentifier Identifier
        => new(2022, 9, "Rope Bridge");

    public Task<string> SolvePartOne(string[] input, CancellationToken cancellationToken)
    {
        return Task.FromResult(Solve(input, 2).Last().Visited.Count.ToString());
    }

    public Task<string> SolvePartTwo(string[] input, CancellationToken cancellationToken)
    {
        return Task.FromResult(Solve(input, 10).Last().Visited.Count.ToString());
    }

    private Knot[] Solve(ReadOnlySpan<string> input, int knotCount)
    {
        var knots = new Knot[knotCount];
        for (int i = 0; i < knotCount; i++)
        {
            knots[i] = new Knot();
        }

        foreach (var line in input)
        {
            var direction = line[0];
            var steps = int.Parse(line[2..]);

            for (int i = 0; i < steps; i++)
            {
                Vector2 move = direction switch
                {
                    'U' => new Vector2(0, 1),
                    'D' => new Vector2(0, -1),
                    'L' => new Vector2(-1, 0),
                    'R' => new Vector2(1, 0),
                    _ => throw new InvalidOperationException($"'{line[0]}' is not a valid direction")
                };

                knots[0].Move(move);
                for (int j = 1; j < knots.Length; j++)
                {
                    knots[j].Follow(knots[j - 1]);
                }
            }
        }

        return knots;
    }

    private class Knot
    {
        public Vector2 CurrentPosition { get; private set; }

        public HashSet<Vector2> Visited { get; } = new();

        public Knot()
        {
            CurrentPosition = new Vector2(0, 0);
            Visited.Add(CurrentPosition);
        }

        public void Move(Vector2 vector)
        {
            CurrentPosition += vector;
            Visited.Add(CurrentPosition);
        }

        public void Follow(Knot other)
        {
            if (GetDistanceTo(other) > 1)
            {
                var dif = other.CurrentPosition - CurrentPosition;
                var move = new Vector2(Math.Sign(dif.X), Math.Sign(dif.Y));
                Move(move);
            }
        }

        public int GetDistanceTo(Knot otherKnot)
            => Convert.ToInt32((otherKnot.CurrentPosition - CurrentPosition).Length());
    }
}
