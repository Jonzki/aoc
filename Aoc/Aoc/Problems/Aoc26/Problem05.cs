using System.Buffers;

namespace Aoc.Problems.Aoc26;

/// <summary>
/// https://adventofcode.com/2026/day/5
/// </summary>
public class Problem05 : IProblem
{
    public object Solve1(string input)
    {
        // Parse the microwave.
        var microwave = new Microwave(input);

        // Number reached -> button (index) sequence.
        var reachable = new Dictionary<int, int[]>();

        // 0 is always reachable, with zero presses.
        reachable.Add(0, []);

        // At most three button presses. Doable with a triple loop.

        for (var b1 = 0; b1 < microwave.Buttons.Length; ++b1)
        {
            // Try one button sequences here.
            microwave.Reset();
            microwave.PressButton(b1);

            reachable.TryAdd(microwave.Register, [b1]);

            // Move on to two button sequences.
            for (var b2 = 0; b2 < microwave.Buttons.Length; ++b2)
            {
                microwave.Reset();
                microwave.PressButton(b1);
                microwave.PressButton(b2);

                reachable.TryAdd(microwave.Register, [b1, b2]);

                // And finally, 3 button sequences.
                for (var b3 = 0; b3 < microwave.Buttons.Length; ++b3)
                {
                    microwave.Reset();

                    microwave.PressButton(b1);
                    microwave.PressButton(b2);
                    microwave.PressButton(b3);

                    reachable.TryAdd(microwave.Register, [b1, b2, b3]);
                }
            }
        }

        foreach (var rKey in reachable.Keys.OrderBy(x => x))
        {
            var text = $"{rKey}:";
            foreach (var i in reachable[rKey])
            {
                text += " " + microwave.Buttons[i];
            }

            Console.WriteLine(text);
        }

        // Our result is the sum of all (distinct) reachable numbers.
        return reachable.Keys.Sum();
    }

    public object Solve2(string input)
    {
        // Parse the microwave.
        var microwave = new Microwave(input);

        // Numbers reached. In part 2 the sequence does not matter.
        var reachable = new HashSet<int>();
        var processed = new HashSet<int>();

        // 0 is always reachable (with zero button presses)
        reachable.Add(0);

        // Part 2 wants to find all numbers reachable with any button press.
        // Should loop until we detect no more reachable numbers.

        bool madeChanges = false;
        do
        {
            var newReachables = new HashSet<int>();
            foreach (var r in reachable)
            {
                // This number has been processed earlier - skip.
                if (processed.Contains(r))
                {
                    continue;
                }

                // Try to press each key from this register position, see if we can't add any new register values.
                foreach (var b in microwave.Buttons)
                {
                    microwave.Reset(r);
                    microwave.PressButton(b);

                    // Only add the reachable if it was less than 10000 (4 digits).
                    if (microwave.Register < 10_000)
                    {
                        newReachables.Add(microwave.Register);
                    }
                }

                processed.Add(r);
            }

            if (newReachables.Count > 0)
            {
                reachable.AddRange(newReachables);
                madeChanges = true;
            }
            else
            {
                // No new numbers found.
                madeChanges = false;
                break;
            }
        } while (madeChanges);

        // Our result is again the sum of all (distinct) reachable numbers.
        return reachable.Sum();
    }

    public class Microwave
    {
        public int Register { get; private set; }

        public MicrowaveButton[] Buttons { get; init; }

        public Microwave(string input)
        {
            // Initial register is zero.
            Register = 0;

            if (string.IsNullOrWhiteSpace(input))
            {
                Buttons = [];
            }
            else
            {
                Buttons = input
                    .Split(' ')
                    .Select(ParseButton)
                    .ToArray();
            }
        }

        public static MicrowaveButton ParseButton(string input)
        {
            var trimmed = input.TrimStart('[').TrimEnd(']');

            // We have only 6 actions - simple enough to parse these specifically.
            if (trimmed == "bksp")
            {
                return new MicrowaveButton(MicrowaveOperation.Backspace, -1, -1);
            }
            else if (trimmed == "oct")
            {
                return new MicrowaveButton(MicrowaveOperation.Octal, -1, -1);
            }
            else if (trimmed.StartsWith('*'))
            {
                return new MicrowaveButton(MicrowaveOperation.Multiply, int.Parse(trimmed.Substring(1)), -1);
            }
            else if (trimmed.StartsWith('/'))
            {
                return new MicrowaveButton(MicrowaveOperation.Divide, int.Parse(trimmed.Substring(1)), -1);
            }
            else if (trimmed.Contains("->"))
            {
                var parts = trimmed.Split("->");
                return new MicrowaveButton(MicrowaveOperation.Replace, int.Parse(parts[0]), int.Parse(parts[1]));
            }
            else
            {
                return new MicrowaveButton(MicrowaveOperation.Append, int.Parse(trimmed), -1);
            }
        }

        /// <summary>
        /// Resets the Microwave register.
        /// </summary>
        public void Reset(int value = 0)
        {
            Register = value;
        }

        /// <summary>
        /// Presses a previously parsed button at the given index.
        /// </summary>
        /// <param name="index"></param>
        public void PressButton(int index)
        {
            if (index < 0 || index >= Buttons.Length)
            {
                throw new IndexOutOfRangeException($"Index {index} is not valid with {Buttons.Length} buttons.");
            }
            PressButton(Buttons[index]);
        }

        public void PressButton(MicrowaveButton button)
        {
            switch (button.Operation)
            {
                case MicrowaveOperation.Append:
                    Register *= 10;
                    Register += button.OperandA;
                    break;

                case MicrowaveOperation.Multiply:
                    Register *= button.OperandA;
                    break;

                case MicrowaveOperation.Divide:
                    Register /= button.OperandA;
                    break;

                case MicrowaveOperation.Replace:
                    Replace(button.OperandA, button.OperandB);
                    break;

                case MicrowaveOperation.Octal:
                    ConvertOctal();
                    break;

                case MicrowaveOperation.Backspace:
                    Register /= 10;
                    break;

                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        /// <summary>
        /// Replaces all digits A with B in the register.
        /// </summary>
        /// <param name="operandA"></param>
        /// <param name="operandB"></param>
        private void Replace(int operandA, int operandB)
        {
            int digitCount = Register == 0 ? 1 : (int)Math.Ceiling(Math.Log10(Register));

            var digits = ArrayPool<int>.Shared.Rent(digitCount);

            var temp = Register;
            for (var i = 0; i < digitCount; ++i)
            {
                digits[i] = temp % 10;

                // If our digit is the operand to replace, then replace it.
                if (digits[i] == operandA)
                {
                    digits[i] = operandB;
                }

                temp /= 10;
            }

            // Construct the replaced number.
            Register = 0;
            for (var i = 0; i < digitCount; ++i)
            {
                Register *= 10;
                Register += digits[digitCount - 1 - i];
            }

            // Remember to return our array.
            ArrayPool<int>.Shared.Return(digits);
        }

        private void ConvertOctal()
        {
            var output = 0;

            var rem = Register;
            for (var pow = 8; pow >= 0; --pow)
            {
                var p = (int)Math.Pow(8, pow);
                if (p > Register)
                {
                    continue;
                }

                var newRem = rem % p;

                output *= 10;
                output += rem / p;

                rem = newRem;
            }

            Register = output;
        }
    }

    public enum MicrowaveOperation
    {
        Append,
        Multiply,
        Divide,
        Replace,
        Octal,
        Backspace
    }

    /// <summary>
    /// Describes a single Microwave Action.
    /// </summary>
    /// <param name="Operation"></param>
    /// <param name="OperandA"></param>
    /// <param name="OperandB"></param>
    public record struct MicrowaveButton(MicrowaveOperation Operation, int OperandA, int OperandB)
    {
        public override string ToString() => Operation switch
        {
            MicrowaveOperation.Append => $"[{OperandA}]",
            MicrowaveOperation.Multiply => $"[*{OperandA}]",
            MicrowaveOperation.Divide => $"[/{OperandA}]",
            MicrowaveOperation.Replace => $"[{OperandA}->{OperandB}]",
            MicrowaveOperation.Octal => "[oct]",
            MicrowaveOperation.Backspace => "[bksp]",
            _ => throw new ArgumentOutOfRangeException()
        };
    };
}
