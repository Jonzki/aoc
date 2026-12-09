using System.Linq;
using Aoc.Problems.Aoc26;

namespace Aoc.Tests.Problems.Aoc26;

[TestClass]
public class Problem05Tests : ProblemTests<Problem05>
{
    private const string SmallInput = "[9] [*9] [/2] [1->9] [oct] [bksp]";

    private object CorrectOutput1 => 4268;

    private object CorrectOutput2 => 35332647;

    [TestMethod]
    public void Part1_SmallInput_Is_Correct() => RunPart1(CorrectOutput1, SmallInput);

    [TestMethod]
    public void Part2_SmallInput_Is_Correct() => RunPart2(CorrectOutput2, SmallInput);

    [TestMethod]
    public void Microwave_Ctor_Works()
    {
        var microwave = new Problem05.Microwave(SmallInput);
        microwave.Buttons.Should().HaveCount(6);

        Problem05.MicrowaveOperation[] expectedOperations =
        [
            Problem05.MicrowaveOperation.Append,
            Problem05.MicrowaveOperation.Multiply,
            Problem05.MicrowaveOperation.Divide,
            Problem05.MicrowaveOperation.Replace,
            Problem05.MicrowaveOperation.Octal,
            Problem05.MicrowaveOperation.Backspace
        ];
        microwave.Buttons.Select(b => b.Operation).Should().BeEquivalentTo(expectedOperations);

        int[] expectedOperands1 = [9, 9, 2, 1, -1, -1];
        microwave.Buttons.Select(b => b.OperandA).Should().BeEquivalentTo(expectedOperands1);

        int[] expectedOperands2 = [-1, -1, -1, 9, -1, -1];
        microwave.Buttons.Select(b => b.OperandB).Should().BeEquivalentTo(expectedOperands2);
    }

    [TestMethod]
    public void ParseButton_Works()
    {
        // Quick shortcuts for the functions we're testing.
        Problem05.MicrowaveButton Parse(string input) => Problem05.Microwave.ParseButton(input);

        // Buttons from problem description.
        Parse("[3]").Should().BeEquivalentTo(new Problem05.MicrowaveButton(Problem05.MicrowaveOperation.Append, 3, -1));
        Parse("[*11]").Should().BeEquivalentTo(new Problem05.MicrowaveButton(Problem05.MicrowaveOperation.Multiply, 11, -1));
        Parse("[/7]").Should().BeEquivalentTo(new Problem05.MicrowaveButton(Problem05.MicrowaveOperation.Divide, 7, -1));
        Parse("[1->8]").Should().BeEquivalentTo(new Problem05.MicrowaveButton(Problem05.MicrowaveOperation.Replace, 1, 8));
        Parse("[oct]").Should().BeEquivalentTo(new Problem05.MicrowaveButton(Problem05.MicrowaveOperation.Octal, -1, -1));
        Parse("[bksp]").Should().BeEquivalentTo(new Problem05.MicrowaveButton(Problem05.MicrowaveOperation.Backspace, -1, -1));
    }

    [TestMethod]
    public void Microwave_Octal_Works()
    {
        var microwave = new Problem05.Microwave("[oct]");

        // Prepare value 123 first.
        microwave.PressButton(new Problem05.MicrowaveButton(Problem05.MicrowaveOperation.Append, 1, -1));
        microwave.PressButton(new Problem05.MicrowaveButton(Problem05.MicrowaveOperation.Append, 2, -1));
        microwave.PressButton(new Problem05.MicrowaveButton(Problem05.MicrowaveOperation.Append, 3, -1));

        microwave.Register.Should().Be(123);

        // If the screen currently shows 123, pushing [oct] would change the value to 173
        microwave.PressButton(new Problem05.MicrowaveButton(Problem05.MicrowaveOperation.Octal, -1, -1));
        microwave.Register.Should().Be(173);

        // pushing [oct] a second time would change the value to 255
        microwave.PressButton(new Problem05.MicrowaveButton(Problem05.MicrowaveOperation.Octal, -1, -1));
        microwave.Register.Should().Be(255);
    }

    [TestMethod]
    public void Microwave_Replace_Works()
    {
        var microwave = new Problem05.Microwave("[1->8]");

        // Prepare value 101.
        microwave.PressButton(new Problem05.MicrowaveButton(Problem05.MicrowaveOperation.Append, 1, -1));
        microwave.PressButton(new Problem05.MicrowaveButton(Problem05.MicrowaveOperation.Append, 0, -1));
        microwave.PressButton(new Problem05.MicrowaveButton(Problem05.MicrowaveOperation.Append, 1, -1));
        microwave.Register.Should().Be(101);

        // Press [1->8]
        microwave.PressButton(new Problem05.MicrowaveButton(Problem05.MicrowaveOperation.Replace, 1, 8));
        microwave.Register.Should().Be(808);

        // Reset to zero, press [0->8], should have 8 after.
        microwave.Reset();
        microwave.PressButton(new Problem05.MicrowaveButton(Problem05.MicrowaveOperation.Replace, 0, 8));
        microwave.Register.Should().Be(8);

        // Reset to zero, prepare value 123, then press [2->4]. Should have 143.
        microwave.Reset();
        microwave.PressButton(new Problem05.MicrowaveButton(Problem05.MicrowaveOperation.Append, 1, -1));
        microwave.PressButton(new Problem05.MicrowaveButton(Problem05.MicrowaveOperation.Append, 2, -1));
        microwave.PressButton(new Problem05.MicrowaveButton(Problem05.MicrowaveOperation.Append, 3, -1));
        microwave.PressButton(new Problem05.MicrowaveButton(Problem05.MicrowaveOperation.Replace, 2, 4));
        microwave.Register.Should().Be(143);
    }

    [DataTestMethod]
    [DataRow("", 0)]
    [DataRow("[9] [oct] [bksp]", 1)]
    [DataRow("[9] [oct]", 11)]
    [DataRow("[9] [*9] [/2]", 40)]
    [DataRow("[9] [*9] [1->9]", 89)]
    public void Microwave_ButtonSequence_Works(string input, int expectedRegister)
    {
        var microwave = new Problem05.Microwave(input);
        for (var i = 0; i < microwave.Buttons.Length; ++i)
        {
            microwave.PressButton(i);
        }
        microwave.Register.Should().Be(expectedRegister);
    }
}