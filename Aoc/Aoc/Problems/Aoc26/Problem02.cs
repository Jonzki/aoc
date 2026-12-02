namespace Aoc.Problems.Aoc26;

/// <summary>
/// https://adventofcode.com/2026/day/2
/// </summary>
public class Problem02 : IProblem
{
    public object Solve1(string input)
    {
        var robot = new Robot(input);
        robot.RunProgram1();
        return robot.DistanceTravelled;
    }

    public object Solve2(string input)
    {
        var robot = new Robot(input);
        robot.RunProgram2();
        return robot.DistanceTravelled;
    }

    private class Robot
    {
        public Robot(string program)
        {
            Program = program;
        }

        public string Program { get; init; }

        public int Position { get; private set; } = 0;

        public int DistanceTravelled { get; private set; } = 0;

        private const int ColorCount = 6;
        private static readonly char[] Colors = ['r', 'o', 'y', 'g', 'b', 'v'];

        private char ColorAt(int index) => Colors[index % 6];

        /// <summary>
        /// Scans ahead for the next position of the input color.
        /// </summary>
        /// <param name="color"></param>
        /// <returns></returns>
        private int FindNextIndex(char color)
        {
            // 6 colors repeating = at most 6 positions to scan.
            for (var i = 0; i < 6; ++i)
            {
                if (ColorAt(Position + 1 + i) == color)
                {
                    return Position + 1 + i;
                }
            }
            throw new InvalidOperationException($"Could not find color '{color}' in 6 next positions.");
        }

        /// <summary>
        /// Runs through the entire robot program.
        /// <see cref="Position"/> and <see cref="DistanceTravelled"/> are updated.
        /// </summary>
        public void RunProgram1()
        {
            for (var i = 0; i < Program.Length; i++)
            {
                var nextPosition = FindNextIndex(Program[i]);
                // Add distance travelled first.
                DistanceTravelled += (nextPosition - Position);
                Position = nextPosition;
            }
        }

        /// <summary>
        /// Finds the longest distance program that can be executed from the input and runs it.
        /// <see cref="Position"/> and <see cref="DistanceTravelled"/> are updated.
        /// </summary>
        public void RunProgram2()
        {
            // Start with an inventory of how many entries of each color the program has.
            var colorCounts = Program
                .GroupBy(c => c)
                .ToDictionary(c => c.Key, c => c.Count());

            // Fill in any missing colors.
            foreach (var c in Colors)
            {
                colorCounts.TryAdd(c, 0);
            }

            // Consume each color from the inventory.
            for (var i = 0; i < Program.Length; ++i)
            {
                // Try to move as far as possible first, then try closer positions.
                for (var j = 6; j > 0; --j)
                {
                    var nextColor = ColorAt(Position + j);
                    if (colorCounts[nextColor] > 0)
                    {
                        // Still have entries for this color.
                        colorCounts[nextColor]--;
                        Position += j;
                        DistanceTravelled += j;
                        break;
                    }
                }
            }
        }
    }
}
