using System.Linq;
using Aoc.Problems.Aoc26;

namespace Aoc.Tests.Problems.Aoc26;

[TestClass]
public class Problem04Tests : ProblemTests<Problem04>
{
    private const string SmallInput1 = """
                                      rgbrgbrgbr
                                      ?rv
                                      o??v???y
                                      ??bg?v??
                                      ??b?????
                                      ???
                                      """;

    private object CorrectOutput1 => 16;

    private const string SmallInput2 = """
                                       rro??
                                       ?g
                                       ?g???
                                       ??r?????
                                       ??g?
                                       ??
                                       yy?v?o
                                       ???v
                                       b?g??
                                       ?y??v?or
                                       ????r?o
                                       ??
                                       ?????
                                       ?r??v?r
                                       """;

    private object CorrectOutput2 => 16;

    [TestMethod]
    public void Part1_SmallInput_Is_Correct() => RunPart1(CorrectOutput1, SmallInput1);

    [TestMethod]
    public void Part2_SmallInput_Is_Correct() => RunPart2(CorrectOutput2, SmallInput2);

    [DataTestMethod]
    [DataRow("rgbrgbrgbr", 3)]
    [DataRow("?rv", 2)]
    [DataRow("o??v???y", 5)]
    [DataRow("??bg?v??", 4)]
    [DataRow("??b?????", 1)]
    [DataRow("???", 1)]
    [DataRow("??r??", 1)]
    [DataRow("r???r", 1)] // single r works
    [DataRow("r???b", 3)] // rbb would work
    [DataRow("rb", 2)]
    public void CalculateMinimumInstructions_WorksFor_SmallInputs(string input, int expectedInstructions)
    {
        var barcode = new Problem04.Barcode(input.ToCharArray());
        barcode.CalculateMinimumInstructions().Should().Be(expectedInstructions);
    }

    [TestMethod]
    public void IsValidPattern_WorksFor_SmallInputs()
    {
        var barcode = new Problem04.Barcode("rgbrgbrgbr".ToCharArray());

        barcode.IsValidPattern(['r']).Should().BeFalse();
        barcode.IsValidPattern(['r', 'g']).Should().BeFalse();
        barcode.IsValidPattern(['r', 'g', 'b']).Should().BeTrue();
    }

    [TestMethod]
    public void IsValidWildcard_WorksFor_SmallInputs()
    {
        var barcode = new Problem04.Barcode("rgbrgbrgbr".ToCharArray());

        var patternLength = 3;

        barcode.IsValidWildcard(0, patternLength, 'r').Should().BeTrue();
        barcode.IsValidWildcard(1, patternLength, 'g').Should().BeTrue();
        barcode.IsValidWildcard(2, patternLength, 'b').Should().BeTrue();

        barcode.IsValidWildcard(0, patternLength, 'g').Should().BeFalse();
    }
}