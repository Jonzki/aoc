using Aoc.Problems.Aoc26;

namespace Aoc.Tests.Problems.Aoc26;

[TestClass]
public class Problem01Tests : ProblemTests<Problem01>
{
    private const string SmallInput = """
                                      57
                                      57
                                      55
                                      57
                                      76
                                      78
                                      57
                                      45
                                      43
                                      78
                                      43
                                      76
                                      43
                                      78
                                      57
                                      45
                                      57
                                      76
                                      43
                                      43
                                      76
                                      """;

    private object CorrectOutput1 => 186276;

    private object CorrectOutput2 => 193050;

    [TestMethod]
    public void Part1_SmallInput_Is_Correct() => RunPart1(CorrectOutput1, SmallInput);

    [TestMethod]
    public void Part2_SmallInput_Is_Correct() => RunPart2(CorrectOutput2, SmallInput);
}