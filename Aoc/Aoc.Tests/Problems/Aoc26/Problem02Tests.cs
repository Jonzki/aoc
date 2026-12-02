using Aoc.Problems.Aoc26;

namespace Aoc.Tests.Problems.Aoc26;

[TestClass]
public class Problem02Tests : ProblemTests<Problem02>
{
    private const string SmallInput = "";

    private object CorrectOutput2 => -1;

    [DataTestMethod]
    [DataRow("obbvb", 16)]
    [DataRow("roygbv", 11)]
    [DataRow("vbgyor", 30)]
    [DataRow("vvvvvv", 35)]
    public void Part1_SmallInput_Is_Correct(string program, int expectedOutput) => RunPart1(expectedOutput, program);

    [DataTestMethod]
    [DataRow("rybryb", 32)]
    [DataRow("vrvbvg", 33)]
    [DataRow("groovyyoyo", 55)]
    [DataRow("roygbvroygbvroygbv", 103)]
    public void Part2_SmallInput_Is_Correct(string program, int expectedOutput) => RunPart2(expectedOutput, program);
}