using System.Drawing;

namespace Aoc.Problems.Aoc26;

public class Problem06 : IProblem
{
    public object Solve1(string input)
    {
        var map = Map.ParseMap(input);

        CalculateLightPositions(map);

        // All positions should now be filled. For part 1, find the middle point.
        var midPoint = map.GridSize / 2;

        return map.Grid[midPoint, midPoint];
    }

    public object Solve2(string input)
    {
        // In part 2 we look for specific orientation of the Map.
        // We need to be able to rotate the grid, as well as flip horizontally or vertically.
        // There are not that many options for rotation here, so we should run this interactively.
        // In my case a single horizontal flip gave us the result.

        // Start by parsing the map like before.
        var map = Map.ParseMap(input);
        CalculateLightPositions(map);

        // Print the map on each iteration if its a small test map.
        Print(map);
        Console.WriteLine("Interactive mode: Rotate with r/l, flip with h/v. Any other key to quit.");

        do
        {
            var key = Console.ReadKey(true);
            if (key.Key == ConsoleKey.H)
            {
                map.FlipHorizontal();
            }
            else if (key.Key == ConsoleKey.V)
            {
                map.FlipVertical();
            }
            else if (key.Key == ConsoleKey.L)
            {
                map.RotateLeft();
            }
            else if (key.Key == ConsoleKey.R)
            {
                map.RotateRight();
            }
            else
            {
                break;
            }

            Print(map);
        } while (true);

        return -1;
    }

    /// <summary>
    /// Calculates positions for each Light on the map.
    /// </summary>
    /// <param name="map"></param>
    /// <exception cref="InvalidOperationException"></exception>
    private void CalculateLightPositions(Map map)
    {
        // Fill in the edges first.
        // Start with the top left corner. Corner positions have exactly two neighbors.
        // Pick any such corner as our starting point.
        var corner = map.Lights.Values.First(l => l.NearIds.Count == 2);

        map.SetLightPosition(corner, 0, 0);

        // Also seed the light just below this.
        var below = map.Lights[corner.NearIds.First()];
        map.SetLightPosition(below, 0, 1);

        // Process the top edge.
        for (var x = 1; x < map.GridSize - 1; ++x)
        {
            // Edge positions have 3 adjacent lights.
            // Our candidates are the ones where the light to the left is one of these.
            var candidates = map.Lights.Values
                .Where(l => l.Position == null && l.NearIds.Count == 3 && l.NearIds.Contains(map.GetLightByPosition(x - 1, 0).Id))
                .ToArray();

            var downLeft = map.GetLightByPosition(x - 1, 1);

            // Check through the candidates. Should find one that has a "near neighbor" with the down-left light.
            foreach (var c in candidates)
            {
                var nearNeighbor = c.NearIds.FirstOrDefault(n =>
                    map.Lights[n].NearIds.Contains(downLeft.Id));
                if (nearNeighbor > 0)
                {
                    // This candidate is suitable. Assign position and move to next.
                    map.SetLightPosition(c, x, 0);
                    map.SetLightPosition(map.GetLightById(nearNeighbor), x, 1);
                    break;
                }
            }
        }

        // Top Right corner is simple. 2 neighbors, one of which must be the last ID we filled.
        var topRight = map.Lights.Values.First(l =>
            l.Position == null
            && l.NearIds.Count == 2
            && l.NearIds.Contains(map.GetLightByPosition(map.GridSize - 2, 0).Id));
        map.SetLightPosition(topRight, map.GridSize - 1, 0);

        // Same routine for left edge. To make this exactly the same calculation, reset the (0,1) light we seeded before.
        below.Position = null;
        map.Grid[0, 1] = 0;

        for (var y = 1; y < map.GridSize - 1; ++y)
        {
            // Edge positions have 3 adjacent lights.
            // Our candidates are the ones where the light above is one of these.
            var candidates = map.Lights.Values
                .Where(l => l.Position == null && l.NearIds.Count == 3 && l.NearIds.Contains(map.GetLightByPosition(0, y - 1).Id))
                .ToArray();

            var upRight = map.GetLightByPosition(1, y - 1);

            // Check through the candidates. Should find one that has a "near neighbor" with the down-left light.
            foreach (var c in candidates)
            {
                var nearNeighbor = c.NearIds.FirstOrDefault(n =>
                    map.Lights[n].NearIds.Contains(upRight.Id));
                if (nearNeighbor > 0)
                {
                    // This candidate is suitable. Assign position and move to next.
                    map.SetLightPosition(c, 0, y);
                    map.SetLightPosition(map.GetLightById(nearNeighbor), 1, y);
                    break;
                }
            }
        }

        // Bottom left corner. 2 neighbors, one of which must be the last ID we filled.
        var bottomLeft = map.Lights.Values.First(l =>
            l.Position == null
            && l.NearIds.Count == 2
            && l.NearIds.Contains(map.GetLightByPosition(0, map.GridSize - 2).Id));
        map.SetLightPosition(bottomLeft, 0, map.GridSize - 1);

        // Rest of the lights can now be resolved simply by looking for left and top neighbors.
        for (var x = 1; x < map.GridSize; ++x)
        {
            for (var y = 1; y < map.GridSize; ++y)
            {
                var isCorner = x == map.GridSize - 1 && y == map.GridSize - 1;
                var isEdge = x == map.GridSize - 1 || y == map.GridSize - 1;

                // Corners have 2 neighbors, non-corner edges 3 and others 4.
                var nearCount = isCorner ? 2 : isEdge ? 3 : 4;

                var idLeft = map.Grid[x - 1, y];
                var idAbove = map.Grid[x, y - 1];

                // Should find exactly one candidate.
                var candidates = map.Lights.Values.Where(l =>
                    l.Position == null
                    && l.NearIds.Count == nearCount
                    && l.NearIds.Contains(idLeft)
                    && l.NearIds.Contains(idAbove)
                ).ToArray();

                if (candidates.Length != 1)
                {
                    throw new InvalidOperationException($"Non-1 candidates for position ({x},{y})");
                }

                map.SetLightPosition(candidates[0], x, y);
            }
        }
    }

    /// <summary>
    /// Prints the current map state.
    /// </summary>
    /// <param name="map"></param>
    private void Print(Map map)
    {
        if (map.GridSize < 4)
        {
            Console.WriteLine("Map:");
            for (var x = 0; x < map.GridSize; ++x)
            {
                for (var y = 0; y < map.GridSize; ++y)
                {
                    Console.Write($"{map.Grid[x, y]}");
                }
                Console.WriteLine("");
            }
        }

        // Print the positions of lights 1, 2 and 3.
        var l1 = map.GetLightById(1).Position!.Value;
        var l2 = map.GetLightById(2).Position!.Value;
        var l3 = map.GetLightById(3).Position!.Value;
        Console.WriteLine($"L1 {l1}; L2 {l2}; L3 {l3}");

        // Our target positions are as follows:
        Point2D t1 = (47, 30), t2 = (29, 59), t3 = (56, 35);

        // Our coordinates may be shifted.
        bool atTarget =
            (l2 - l1).PositionEquals(t2 - t1)
            && (l3 - l2).PositionEquals(t3 - t2)
            && (l3 - l1).PositionEquals(t3 - t1);
        if (atTarget)
        {
            Console.WriteLine("At (scaled) target!");

            var diff = t1 - l1;

            Console.WriteLine($"Scaled: {l1 + diff}; {l2 + diff}; {l3 + diff}");

            var targetPoint = map.GetLightById(2026);
            Console.WriteLine($"Light 2026 at: {targetPoint.Position + diff}");
        }
    }

    public class Map
    {
        public required Dictionary<int, Light> Lights { get; init; }

        public required int[,] Grid { get; init; }

        public int GridSize { get; init; }

        /// <summary>
        /// Parses a Map from the input string.
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public static Map ParseMap(string input)
        {
            var lights = ParseLights(input);

            // Key assumption: the IDs form a square grid.
            // Find the side length.
            var len = (int)Math.Sqrt(lights.Keys.Count);

            var grid = new int[len, len];
            for (var x = 0; x < len; ++x)
            {
                for (var y = 0; y < len; ++y)
                {
                    grid[x, y] = 0;
                }
            }

            return new Map { Lights = lights, Grid = grid, GridSize = len };
        }

        /// <summary>
        /// Parses all point pairs from input, filters out duplicates (reverse direction).
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public static Dictionary<int, Light> ParseLights(string input)
        {
            var lights = new Dictionary<int, Light>();

            foreach (var line in input.SplitLines())
            {
                // Split left and right side.
                var parts = line.Split('-');

                // Right part can have multiple points, separated by comma.
                var rightParts = parts[1].Split(',');

                foreach (var r in rightParts)
                {
                    var a = int.Parse(parts[0]);
                    var b = int.Parse(r);

                    lights.TryAdd(a, new Light { Id = a, NearIds = [], Position = null });
                    lights.TryAdd(b, new Light { Id = b, NearIds = [], Position = null });

                    lights[a].NearIds.Add(b);
                    lights[b].NearIds.Add(a);
                }
            }

            return lights;
        }

        public Light GetLightById(int id) => Lights[id];

        public Light GetLightByPosition(int x, int y)
        {
            if (Grid[x, y] == 0)
            {
                throw new InvalidOperationException($"Position ({x},{y}) has no Light.");
            }
            return GetLightById(Grid[x, y]);
        }

        public void SetLightPosition(Light light, int x, int y)
        {
            Grid[x, y] = light.Id;
            light.Position = (x, y);
        }

        /// <summary>
        /// Flips the Map horizontally.
        /// </summary>
        public void FlipHorizontal()
        {
            Console.WriteLine("Horizontal Flip");
            for (var y = 0; y < GridSize; ++y)
            {
                for (var x = 0; x < GridSize / 2; ++x)
                {
                    var l = Grid[x, y];
                    var r = Grid[GridSize - 1 - x, y];

                    Grid[x, y] = r;
                    Grid[GridSize - 1 - x, y] = l;

                    Lights[l].Position = (GridSize - 1 - x, y);
                    Lights[r].Position = (x, y);
                }
            }
        }

        /// <summary>
        /// Flips the Map vertically.
        /// </summary>
        public void FlipVertical()
        {
            Console.WriteLine("Vertical Flip");
            for (var y = 0; y < GridSize / 2; ++y)
            {
                for (var x = 0; x < GridSize; ++x)
                {
                    var t = Grid[x, y];
                    var b = Grid[x, GridSize - 1 - y];

                    Grid[x, y] = b;
                    Grid[x, GridSize - 1 - y] = t;

                    Lights[t].Position = (x, GridSize - 1 - y);
                    Lights[b].Position = (x, y);
                }
            }
        }

        /// <summary>
        /// Rotates the Map to the left.
        /// </summary>
        public void RotateLeft()
        {
            var newGrid = new int[GridSize, GridSize];

            Point2D midPoint = (GridSize / 2, GridSize / 2);
            for (var y = 0; y < GridSize; ++y)
            {
                for (var x = 0; x < GridSize; ++x)
                {
                    var newPos = midPoint + (new Point2D(x, y) - midPoint).RotateLeft90();
                    newGrid[newPos.X, newPos.Y] = Grid[x, y];
                }
            }

            for (var y = 0; y < GridSize; ++y)
            {
                for (var x = 0; x < GridSize; ++x)
                {
                    Grid[x, y] = newGrid[x, y];
                    GetLightById(newGrid[x, y]).Position = (x, y);
                }
            }
        }

        /// <summary>
        /// Rotates the Map to the right.
        /// </summary>
        public void RotateRight()
        {
            var newGrid = new int[GridSize, GridSize];

            Point2D midPoint = (GridSize / 2, GridSize / 2);
            for (var y = 0; y < GridSize; ++y)
            {
                for (var x = 0; x < GridSize; ++x)
                {
                    var newPos = midPoint + (new Point2D(x, y) - midPoint).RotateRight90();
                    newGrid[newPos.X, newPos.Y] = Grid[x, y];
                }
            }

            for (var y = 0; y < GridSize; ++y)
            {
                for (var x = 0; x < GridSize; ++x)
                {
                    Grid[x, y] = newGrid[x, y];
                    GetLightById(newGrid[x, y]).Position = (x, y);
                }
            }
        }
    }

    /// <summary>
    /// Describes a single Light in the system.
    /// </summary>
    public class Light
    {
        public required int Id { get; init; }

        public required HashSet<int> NearIds { get; init; }

        public Point2D? Position { get; set; } = null;
    }
}
