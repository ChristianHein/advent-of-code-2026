using Microsoft.VisualBasic.CompilerServices;

namespace AdventOfCode2026.Day01;

public class Puzzle(string[] input) : BasePuzzle(input)
{
    public override int Number => 1;

    private List<int> ParseCalorieSums()
    {
        var sums = new List<int>();
        var currentSum = 0;
        foreach (var line in Input)
        {
            if (line != "")
            {
                currentSum += int.Parse(line);
            }
            else
            {
                sums.Add(currentSum);
                currentSum = 0;
            }
        }

        if (currentSum > 0)
        {
            sums.Add(currentSum);
        }

        return sums;
    }

    public override string Part1Solution()
    {
        return ParseCalorieSums().Max().ToString();
    }

    public override string Part2Solution()
    {
        var sums = ParseCalorieSums();
        sums.Sort();
        sums.Reverse();
        return sums[..3].Sum().ToString();
    }
}
