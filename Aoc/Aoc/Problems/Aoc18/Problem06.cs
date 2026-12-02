namespace Aoc.Problems.Aoc18;

public class Problem06 : IProblem
{
    public object Solve1(string input)
    {
        throw new NotImplementedException();
    }

    public object Solve2(string input)
    {
        throw new NotImplementedException();
    }

    /// <summary>
    /// Parses the input into a Map.
    /// Key is coordinates, value is ID of that coordinate.
    /// </summary>
    /// <param name="input">Raw problem input.</param>
    /// <returns>A Map object for calculations.</returns>
    private static Map ParseInput(string input)
    {
        var points = new List<(int Id, int X, int Y)>();
        var id = 1;

        // Find a bounding box for the points while we parse.
        int minX = int.MaxValue, minY = int.MaxValue, maxX = int.MinValue, maxY = int.MinValue;

        foreach (var line in input.SplitLines())
        {
            var parts = line.Split(',');
            var x = int.Parse(parts[0]);
            var y = int.Parse(parts[1]);

            if (x < minX)
            {
                minX = x;
            }
            if (y < minY)
            {
                minY = y;
            }

            if (x > maxX)
            {
                maxX = x;
            }

            if (y > maxY)
            {
                maxY = y;
            }

            points.Add((id++, x, y));
        }

        // Map dimensions come from the bounding box.
        var width = maxX - minX + 1;
        var height = maxY - minY + 1;
        var offsetX = minX;
        var offsetY = minY;

        // Values will default to zero.
        var mapValues = new int[width, height];

        // Fill in the known points.
        foreach (var point in points)
        {
            mapValues[point.X - offsetX, point.Y - offsetY] = point.Id;
        }

        return new Map
        {
            Width = maxX - minX,
            Height = maxY - minY,
            OffsetX = minX,
            OffsetY = minY,
            Values = mapValues,
            StartPoints = points
        };
    }

    public class Map
    {
        /// <summary>
        /// Map values.
        /// </summary>
        public required int[,] Values { get; init; }

        public required List<(int Id, int X, int Y)> StartPoints { get; init; }

        public int Width { get; init; }
        public int Height { get; init; }

        public int OffsetX { get; init; }
        public int OffsetY { get; init; }
    }
}
