using Aoc.Problems.Aoc26;

namespace Aoc.Tests.Problems.Aoc26;

[TestClass]
public class Problem03Tests : ProblemTests<Problem03>
{
    private static readonly string[] SmallMaps1 =
    [
        // 1 square
        """
        #...#
        .....
        .....
        .....
        #...#
        """,
        // 1 square
        """
        .#..#
        .....
        .....
        .#..#
        .....
        """,
        // 1 square
        """
        .....
        .....
        .##..
        .##..
        .....
        """,
        // 1 square
        """
        #.###
        .##.#
        ##.##
        .#.#.
        .##.#
        """,
        // 2 squares
        """
        #..#
        .##.
        .##.
        #..#
        """,
        // 2 squares
        """
        #...#
        .....
        ..#.#
        .....
        #.#.#
        """,
        // 2 squares
        """
        #...#..
        .......
        ..#...#
        .......
        #...#..
        .......
        ..#...#
        """,
        // 2 squares
        """
        .##..
        .##.#
        .....
        #.##.
        ..##.
        """,
        // 5 squares (4 small, 1 large)
        """
        #.#.#
        .....
        #.#.#
        .....
        #.#.#
        """,
        // 30 squares
        """
        #####
        #####
        #####
        #####
        #####
        """
    ];

    private static readonly int[] SmallMapSquareCounts1 = [1, 1, 1, 1, 2, 2, 2, 2, 5, 30];

    private static readonly string[] SmallMaps2 =
    [
        """
        #...#
        .....
        .....
        .....
        #...#
        """,
        """
        .#...
        ....#
        .....
        #....
        ...#.
        """,
        """
        ..#..
        .....
        #...#
        .....
        ..#..
        """,
        """
        ....#..
        .......
        #......
        .......
        ......#
        .......
        ..#....
        """,
        """
        #..#..#
        .......
        .......
        #..#..#
        .......
        .......
        #..#..#
        """,
        """
        ..#....
        ....#..
        .#....#
        ...#...
        #....#.
        ..#....
        ....#..
        """,
        """
        #.###
        .##.#
        ##.##
        .#.#.
        .##.#
        """,
        """
        #######
        #######
        #######
        #######
        #######
        #######
        #######
        """,
    ];

    private static readonly int[] SmallMapSquareCounts2 = [1, 1, 1, 1, 6, 6, 5, 196];

    [DataTestMethod]
    [DataRow(0)]
    [DataRow(1)]
    [DataRow(2)]
    [DataRow(3)]
    [DataRow(4)]
    [DataRow(5)]
    [DataRow(6)]
    [DataRow(7)]
    [DataRow(8)]
    [DataRow(9)]
    public void Part1_SmallInput_Is_Correct(int mapIndex) =>
        RunPart1(SmallMapSquareCounts1[mapIndex], SmallMaps1[mapIndex]);

    [DataTestMethod]
    [DataRow(0)]
    [DataRow(1)]
    [DataRow(2)]
    [DataRow(3)]
    [DataRow(4)]
    [DataRow(5)]
    [DataRow(6)]
    [DataRow(7)]
    public void Part2_SmallInput_Is_Correct(int mapIndex) => RunPart2(SmallMapSquareCounts2[mapIndex], SmallMaps2[mapIndex]);
}