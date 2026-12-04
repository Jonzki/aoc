namespace Aoc.Problems.Aoc26;

public class Problem03 : IProblem
{
    public object Solve1(string input) => Map.Parse(input).CountSquares();

    public object Solve2(string input) => Map.Parse(input).CountSquares2();

    public class Map
    {
        public required HashSet<Point2D> Trees { get; init; }
        public required int Width { get; init; }
        public required int Height { get; init; }

        public static Map Parse(string input)
        {
            var lines = input.SplitLines();
            if (lines.Length < 1)
            {
                throw new ArgumentException("Map needs to have at least 2 lines.", nameof(input));
            }
            var height = lines.Length;
            var width = lines[0].Length;
            var points = new List<Point2D>();

            for (var y = 0; y < height; ++y)
            {
                for (var x = 0; x < width; ++x)
                {
                    if (lines[y][x] == '#')
                    {
                        points.Add((x, y));
                    }
                }
            }

            return new Map { Width = width, Height = height, Trees = [.. points] };
        }

        /// <summary>
        /// Counts the total amount of squares on the Map.
        /// </summary>
        /// <returns></returns>
        public int CountSquares()
        {
            return Trees.Sum(CountSquares);
        }

        /// <summary>
        /// Counts the amount of squares on the Map where the input tree is the top left corner.
        /// </summary>
        /// <param name="tree"></param>
        /// <returns></returns>
        public int CountSquares(Point2D tree)
        {
            int squareCount = 0;

            // Scan from the tree to the right first.
            for (var x = tree.X + 1; x < Width; ++x)
            {
                // If there's no tree to the right, we cannot have a square here.
                if (!Trees.Contains((x, tree.Y)))
                {
                    continue;
                }

                // If we do, then both trees must have trees the same distance below them.
                var distance = x - tree.X;

                // Bottom left tree
                if (!Trees.Contains((tree.X, tree.Y + distance)))
                {
                    continue;
                }

                // Bottom right tree
                if (!Trees.Contains((x, tree.Y + distance)))
                {
                    continue;
                }

                // Found 4 corners = we have a square.
                ++squareCount;
            }

            return squareCount;
        }

        /// <summary>
        /// Counts the amount of squares on the Map, allowing rotated squares too.
        /// </summary>
        /// <returns></returns>
        public int CountSquares2()
        {
            return Trees.Sum(CountSquares2);
        }

        /// <summary>
        /// Counts the amount of squares on the Map where the input tree is the leftmost (and top) corner.
        /// Allows for rotated trees.
        /// </summary>
        /// <param name="tree"></param>
        /// <returns></returns>
        public int CountSquares2(Point2D tree)
        {
            int squareCount = 0;

            // Scan through all other Trees for potential next corner.
            // This tree should be directly right or right and above,
            // otherwise our input tree cannot be leftmost for a square to form.
            foreach (var tree2 in Trees)
            {
                if (tree2.X <= tree.X)
                {
                    continue;
                }
                if (tree2.Y > tree.Y)
                {
                    continue;
                }

                // We now have two possible trees. Try to locate the two remaining corners.
                // First a vector from out top left corner to top right:
                int diffX = tree2.X - tree.X,
                    diffY = tree2.Y - tree.Y;

                // Then rotate that 90 degrees to the right.
                Point2D ninetyRight = new Point2D(diffX, diffY).RotateRight90();

                // Bottom left corner
                if (!Trees.Contains(tree + ninetyRight))
                {
                    continue;
                }
                // Bottom right corner
                if (!Trees.Contains(tree2 + ninetyRight))
                {
                    continue;
                }

                // 4 corners found - we have a square.
                ++squareCount;
            }

            return squareCount;
        }
    }
}
