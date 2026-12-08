namespace Aoc.Problems.Aoc26;

public class Problem04 : IProblem
{
    public object Solve1(string input)
    {
        var barcodes = input
            .SplitLines()
            .Select(l => new Barcode(l.ToCharArray()))
            .ToArray();

        return barcodes.Sum(b => b.CalculateMinimumInstructions());
    }

    public object Solve2(string input)
    {
        var barcode = new Barcode(input.SplitLines().SelectMany(s => s.ToCharArray()).ToArray());
        return barcode.CalculateMinimumInstructions();
    }

    public class Barcode(char[] Data)
    {
        private static readonly char[] Colors = ['r', 'o', 'y', 'g', 'b', 'v'];

        public int CalculateMinimumInstructions()
        {
            // Try to find any pattern that would be valid.
            for (var length = 1; length <= Data.Length; ++length)
            {
                if (FindValidPattern(length) != null)
                {
                    return length;
                }
            }

            return -1;
        }

        /// <summary>
        /// Attempts to find a valid Pattern of the input Length.
        /// </summary>
        /// <param name="length"></param>
        /// <returns></returns>
        internal char[]? FindValidPattern(int length)
        {
            var charSets = new List<char>[length];

            for (var i = 0; i < length; ++i)
            {
                if (Data[i] == '?')
                {
                    // Wildcard - fill in all available wildcards.
                    charSets[i] = new List<char>();
                    foreach (var c in Colors)
                    {
                        if (IsValidWildcard(i, length, c))
                        {
                            charSets[i].Add(c);
                        }
                    }
                    // If zero wildcard candidates, then we cannot have a valid pattern of this length.
                    if (charSets[i].Count == 0)
                    {
                        return null;
                    }
                }
                else
                {
                    // Specific color, fill from Data.
                    charSets[i] = [Data[i]];
                }
            }

            // We now have theoretically valid charsets - test each combination.
            var indices = new int[charSets.Length];
            for (var i = 0; i < indices.Length; ++i)
            {
                indices[i] = 0;
            }

            var permutations = 1;
            foreach (var c in charSets)
            {
                permutations *= c.Count;
            }

            for (var p = 0; p < permutations; ++p)
            {
                // Construct a pattern.
                var pattern = new char[length];
                for (var i = 0; i < length; ++i)
                {
                    pattern[i] = charSets[i][indices[i]];
                }

                // Test the pattern.
                if (IsValidPattern(pattern))
                {
                    return pattern;
                }

                // If it was not valid, then increment our indices.
                for (var i = 0; i < indices.Length; ++i)
                {
                    indices[i]++;
                    if (indices[i] == charSets[i].Count)
                    {
                        // Rolled over - reset this index to zero, next index will be incremented.
                        indices[i] = 0;
                    }
                    else
                    {
                        // Only one index bump.
                        break;
                    }
                }
            }

            return null;
        }

        /// <summary>
        /// Validates the input color pattern against the loaded Data.
        /// </summary>
        /// <param name="pattern"></param>
        /// <returns></returns>
        public bool IsValidPattern(char[] pattern)
        {
            for (var i = 0; i < Data.Length; ++i)
            {
                if (Data[i] == '?')
                {
                    continue;
                }
                if (Data[i] != pattern[i % pattern.Length])
                {
                    return false;
                }
            }
            return true;
        }

        /// <summary>
        /// Validates the input Replacement at the given index (and all its multiples) against the loaded Data.
        /// </summary>
        /// <param name="index"></param>
        /// <param name="patternLength"></param>
        /// <param name="replacement"></param>
        /// <returns></returns>
        public bool IsValidWildcard(int index, int patternLength, char replacement)
        {
            for (var i = index; i < Data.Length; i += patternLength)
            {
                if (Data[i] == '?')
                {
                    continue;
                }
                if (Data[i] != replacement)
                {
                    return false;
                }
            }
            return true;
        }
    }
}
