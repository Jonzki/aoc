namespace Aoc.Problems.Aoc26;

/// <summary>
/// https://adventofcode.com/2026/day/1
/// </summary>
public class Problem01 : IProblem
{
    public object Solve1(string input)
    {
        // Part 1: find 3 most common IDs and multiply them together.
        return input
            .SplitLines()
            .GroupBy(x => x)
            .OrderByDescending(g => g.Count())
            .Take(3)
            .Select(g => int.Parse(g.Key))
            .Aggregate(1, (accumulator, current) => accumulator * current);
    }

    public object Solve2(string input)
    {
        // Part 2: same thing but 3 least common IDs this time.
        return input
            .SplitLines()
            .GroupBy(x => x)
            .OrderBy(g => g.Count())
            .Take(3)
            .Select(g => int.Parse(g.Key))
            .Aggregate(1, (accumulator, current) => accumulator * current);
    }
}
