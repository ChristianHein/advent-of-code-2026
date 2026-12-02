namespace AdventOfCode2026.Day02;

public class Puzzle(string[] input) : BasePuzzle(input)
{
    public override int Number => 2;

    private const int WaypointCount = 6;
    private const int StartingPosition = 0;

    private List<int> ParseOffsets()
    {
        var program = Input[0];
        return
        [
            .. program.ToCharArray().Select(c =>
            {
                return c switch
                {
                    'r' => 0,
                    'o' => 1,
                    'y' => 2,
                    'g' => 3,
                    'b' => 4,
                    'v' => 5,
                    _ => throw new ArgumentOutOfRangeException(nameof(c), c, null)
                };
            })
        ];
    }

    public override string Part1Solution()
    {
        var offsets = ParseOffsets();
        return CalculateDistance(offsets).ToString();
    }

    public override string Part2Solution()
    {
        var offsets = ParseOffsets();
        var offsetCounts = offsets.CountBy(x => x).ToList();

        // Example: Starting position is 0 -> The best order is [0, 5, 4, 3, 2, 1].
        var offsetsOrderedByLargestDistanceFromStart = Enumerable
            .Range(0, WaypointCount)
            .Select(x => (StartingPosition - x + WaypointCount) % WaypointCount);

        var newProgram = new List<int>();
        foreach (var offset in offsetsOrderedByLargestDistanceFromStart)
        {
            if (offsetCounts.Any(x => x.Key == offset))
            {
                var count = offsetCounts.First(x => x.Key == offset).Value;
                newProgram.AddRange(Enumerable.Repeat(offset, count));
            }
        }

        return CalculateDistance(newProgram).ToString();
    }

    private static int CalculateDistance(List<int> programOffsets)
    {
        var currentOffset = StartingPosition;
        var totalDistance = 0;
        foreach (var nextOffset in programOffsets)
        {
            if (nextOffset == currentOffset)
            {
                totalDistance += WaypointCount;
            }
            else if (nextOffset > currentOffset)
            {
                totalDistance += nextOffset - currentOffset;
            }
            else
            {
                totalDistance += WaypointCount - currentOffset + nextOffset;
            }

            currentOffset = nextOffset;
        }

        return totalDistance;
    }
}
