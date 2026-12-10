using Aoc.Problems.Aoc26;

namespace Aoc.Tests.Problems.Aoc26;

[TestClass]
public class Problem06Tests : ProblemTests<Problem06>
{
    private const string SmallInput = """
                                      7-8
                                      6-9,8
                                      1-4,6
                                      5-7,6,2
                                      9-2,4
                                      3-1
                                      8-3
                                      """;

    private object CorrectOutput1 => 6;

    private object CorrectOutput2 => -1;

    [TestMethod]
    public void Part1_SmallInput_Is_Correct() => RunPart1(CorrectOutput1, SmallInput);

    [TestMethod]
    public void Part2_SmallInput_Is_Correct() => Assert.Inconclusive("Interactive solution - verify manually.");

    [TestMethod]
    public void ParseLights_Works()
    {
        var lights = Problem06.Map.ParseLights("7-8");
        lights.Should().ContainKey(7);
        lights.Should().ContainKey(8);
        lights[7].NearIds.Should().Contain(8);
        lights[8].NearIds.Should().Contain(7);

        lights = Problem06.Map.ParseLights("1-4,6\n6-1");
        lights.Should().HaveCount(3);
        lights.Keys.Should().Contain([1, 4, 6]);

        lights[1].NearIds.Should().Contain([4, 6]);
        lights[4].NearIds.Should().Contain([1]);
        lights[6].NearIds.Should().Contain([1]);
    }
}