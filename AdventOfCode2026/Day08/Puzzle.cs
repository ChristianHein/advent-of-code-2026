namespace AdventOfCode2026.Day08;

public class Puzzle(string[] input) : BasePuzzle(input)
{
    public override int Number => 8;

    private (string seed, long passStart, int passLength) ParseInput()
    {
        var seed = Input[0][6..];
        var passStart = long.Parse(Input[1][16..]);
        var passLength = int.Parse(Input[2][17..]);
        return (seed, passStart, passLength);
    }

    public override string Part1Solution()
    {
        var (seed, passStart, passLength) = ParseInput();

        var pass = "";
        for (var idx = passStart; idx < passStart + passLength; idx++)
        {
            pass += GetLetterAt(seed, idx);
        }

        return pass;
    }

    public override string Part2Solution()
    {
        var (seed, passStart, passLength) = ParseInput();

        passStart += 100_000_000_000_000;

        var pass = "";
        for (var idx = passStart; idx < passStart + passLength; idx++)
        {
            pass += GetLetterAt(seed, idx);
        }

        return pass;
    }

    private static char GetLetterAt(string seed, long idx)
    {
        while (true)
        {
            if (idx <= seed.Length)
            {
                return seed[(int)idx - 1];
            }

            // We calculate the step value N that corresponds to this letter/index.
            // We first subtract the length of the seed, so that we are left with just the "buckets" of reversed
            // letter ranges based on N.
            // Let L be the index of the current letter after subtracting the offset.
            //   We know: (N * (N + 1)) / 2 <= L
            //   We rearrange this to: 0.5 N^2 + 0.5 N - L <= 0
            //   If we assume equality for the moment, we can solve for this quadratic formula (after simplification):
            //     N' = sqrt(0.25 + 2 * L) - 0.5
            //   If N' is exactly a whole number, then N is N' and we are done.
            //   Otherwise, N is ceil(N').
            // With N, we can now calculate the original index of the starting letter for this step, and the (reversed)
            // offset from it.

            var offset = seed.Length;
            var idxAfterOffset = idx - offset;

            var nFloating = Math.Sqrt(0.25 + 2 * idxAfterOffset) - 0.5;
            long n;
            if (Math.Abs(nFloating - Math.Round(nFloating)) < 0.00001)
            {
                n = (long)Math.Round(nFloating);
            }
            else
            {
                n = (long)Math.Ceiling(nFloating);
            }

            var bucketLastIdx = n * (n + 1) / 2;
            var bucketOffset = bucketLastIdx - idxAfterOffset;

            idx = n + bucketOffset;
        }
    }
}
