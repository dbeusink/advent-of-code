using Beusink.AdventOfCode.Components;

using System.Diagnostics.CodeAnalysis;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Security.Cryptography.X509Certificates;

namespace Beusink.AdventOfCode.Puzzles.Y26;

internal sealed class Day3 : IPuzzle
{
    public PuzzleIdentifier Identifier
        => new(2026, 3, "Foggy Forest");

    public Task<string> SolvePartOne(string[] input, CancellationToken cancellationToken = default)
    {
        MapModel map = new(input);
        map.BuildMap();
        int squires = map.CalculateGridAlignedSquires();

        return Task.FromResult(squires.ToString());
    }

    public Task<string> SolvePartTwo(string[] input, CancellationToken cancellationToken = default)
    {
        MapModel map = new(input);
        map.BuildMap();
        int squires = map.CalculateAllSquires();

        return Task.FromResult(squires.ToString());
    }
}

internal class MapModel(string[] mapInput)
{
    private readonly Dictionary<Vector2, TreeModel> _trees = [];

    public void BuildMap()
    {
        for (int y = 0; y < mapInput.Length; y++)
        {
            for (int x = 0; x < mapInput[y].Length; x++)
            {
                if (mapInput[y][x] == '#')
                {
                    TreeModel model = new(new Vector2(x, y));
                    _trees.Add(model.Position, model);
                }
            }
        }
    }

    // Part 1
    public int CalculateGridAlignedSquires()
    {
        // 1. Map tree relationships (down and right)
        foreach (TreeModel tree in _trees.Values)
        {
            MapTreeRelations(tree);
        }

        // 2. Check if a given tree participates as the upper-left corner of a squire
        foreach (TreeModel tree in _trees.Values)
        {
            MapSquireMemberships(tree);
        }

        return _trees.Values.Sum(x => x.MemberOfSquireCount);
    }

    // Part 2: With Vector2 help from ChatGPT :(
    public int CalculateAllSquires()
    {
        int squires = 0;
        foreach(var a in _trees.Keys)
        {
            foreach(var b in _trees.Keys)
            {
                Vector2 side = b - a;
                if (side.X <= 0 || side.Y < 0)
                {
                    continue;
                }

                Vector2 perpendicular = new(-side.Y, side.X);
                Vector2 c = a + perpendicular;
                Vector2 d = b + perpendicular;
                if (_trees.ContainsKey(c) && _trees.ContainsKey(d))
                {
                    squires++;
                }
            }
        }

        return squires;
    }

    private static void MapSquireMemberships(TreeModel tree)
    {
        /*
         * 
         * A tree is a member of a squire when the distance to a tree on the right is the same distance 
         * to a tree down while there is a tree on the right of the down tree and down the right tree with 
         * that exact same distance. After a first match a given tree may participate in further (larger)
         * squire constellations when the next tree down and right have more neighbours in the same column/row.
         * 
         */

        if (tree.Right is null || tree.Down is null)
        {
            return;
        }

        int squires = 0;
        TreeModel? cursorRight = tree.Right;
        while(cursorRight is not null)
        {
            TreeModel? cursorDown = tree.Down;
            while (cursorDown is not null)
            {
                float distanceRight = tree.GetDistanceRight(cursorRight);
                float distanceDown = tree.GetDistanceDown(cursorDown);

                if (distanceRight == distanceDown && cursorRight.Down is not null)
                {
                    TreeModel? cursorDownRight = cursorRight.Down;
                    float distanceDownRight = cursorRight.GetDistanceDown(cursorDownRight);
                    while (cursorDownRight is not null && distanceDownRight != 0 && distanceDownRight <= distanceDown)
                    {
                        if (distanceDown == distanceDownRight)
                        {
                            squires++;
                        }

                        cursorDownRight = cursorDownRight.Down;
                        distanceDownRight = cursorDownRight is null
                            ? 0
                            : cursorRight.GetDistanceDown(cursorDownRight);
                    }
                }

                cursorDown = cursorDown.Down;
            }

            cursorRight = cursorRight.Right;
        }

        tree.MemberOfSquireCount += squires;
    }

    private void MapTreeRelations(TreeModel tree)
    {
        Vector2? right = FindRight(tree.Position);
        if (right is not null)
        {
            tree.Right = _trees[right.Value];
        }

        Vector2? down = FindDown(tree.Position);
        if (down is not null)
        {
            tree.Down = _trees[down.Value];
        }
    }

    private Vector2? FindRight(Vector2 position)
    {
        for(int x=(int)position.X+1; x < mapInput[(int)position.Y].Length; x++)
        {
            if (mapInput[(int)position.Y][x] == '#')
            {
                return new Vector2(x, position.Y);
            }
        }

        return null;
    }

    private Vector2? FindDown(Vector2 position)
    {
        for (int y = (int)position.Y+1; y < mapInput.Length; y++)
        {
            if (mapInput[y][(int)position.X] == '#')
            {
                return new Vector2(position.X, y);
            }
        }

        return null;
    }

    private sealed record TreeModel(Vector2 Position)
    {
        public int MemberOfSquireCount { get; set; } = 0;

        public TreeModel? Right { get; set; } = null;

        public TreeModel? Down { get; set; } = null;

        public float GetDistanceRight(TreeModel right)
        {
            return right.Position.X - Position.X;
        }

        public float GetDistanceDown(TreeModel down)
        {
            return down.Position.Y - Position.Y;
        }

        public float GetDistance(TreeModel tree)
        {
            return Vector2.Distance(Position, tree.Position);
        }
    }

    private readonly record struct Squire(Vector2 A, Vector2 B, Vector2 C, Vector2 D)
    {
        public Vector2[] SquireVertices { get; } = [A, B, C, D];

        public readonly bool IsSameSquire(Squire other)
            => !SquireVertices.Except(other.SquireVertices).Any();

        public override int GetHashCode()
        {
            return base.GetHashCode();
        }
    }
}