namespace AdventOfCode2026.Day01;

public class Puzzle(string[] input) : BasePuzzle(input)
{
    public override int Number => 1;

    private record struct ElvenThings(long Id, int Occurrences);

    private List<ElvenThings> ParseInput()
    {
        return
        [
            .. Input
                .Select(long.Parse)
                .GroupBy(k => k)
                .Select(g => new ElvenThings(g.Key, g.Count()))
        ];
    }

    public override string Part1Solution()
    {
        var things = ParseInput();
        things.Sort((a, b) => a.Occurrences.CompareTo(b.Occurrences));
        things.Reverse();

        var max1Id = things[0].Id;
        var max2Id = things[1].Id;
        var max3Id = things[2].Id;
        return (max1Id * max2Id * max3Id).ToString();
    }

    public override string Part2Solution()
    {
        var things = ParseInput();
        things.Sort((a, b) => a.Occurrences.CompareTo(b.Occurrences));

        var min1Id = things[0].Id;
        var min2Id = things[1].Id;
        var min3Id = things[2].Id;
        return (min1Id * min2Id * min3Id).ToString();
    }
}
