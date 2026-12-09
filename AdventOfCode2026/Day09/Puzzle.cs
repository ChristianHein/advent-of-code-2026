namespace AdventOfCode2026.Day09;

public class Puzzle(string[] input) : BasePuzzle(input)
{
    public override int Number => 9;

    public override string Part1Solution()
    {
        var grid = new Grid(Input);
        FillGridTraces(grid);
        return TotalMainboardCost(grid).ToString();
    }

    public override string Part2Solution()
    {
        return "???";
    }

    private static void FillGridTraces(Grid grid)
    {
        if (grid.IsEmpty)
        {
            return;
        }

        var changeCount = -1;
        while (changeCount != 0)
        {
            changeCount = 0;
            foreach (var (rowIdx, colIdx) in grid)
            {
                if (grid.CharAt(rowIdx, colIdx) != '.')
                {
                    continue;
                }

                var above = grid.Above(rowIdx, colIdx);
                var right = grid.Right(rowIdx, colIdx);
                var below = grid.Below(rowIdx, colIdx);
                var left = grid.Left(rowIdx, colIdx);

                // Two trace connections are possible
                if (TraceAbove(above) && !TraceRight(right) && TraceBelow(below) && !TraceLeft(left))
                {
                    grid[rowIdx][colIdx] = '|';
                    changeCount++;
                }

                if (!TraceAbove(above) && TraceRight(right) && !TraceBelow(below) && TraceLeft(left))
                {
                    grid[rowIdx][colIdx] = '-';
                    changeCount++;
                }

                if (TraceAbove(above) && TraceRight(right) && !TraceBelow(below) && !TraceLeft(left))
                {
                    grid[rowIdx][colIdx] = 'L';
                    changeCount++;
                }

                if (!TraceAbove(above) && TraceRight(right) && TraceBelow(below) && !TraceLeft(left))
                {
                    grid[rowIdx][colIdx] = 'F';
                    changeCount++;
                }

                if (!TraceAbove(above) && !TraceRight(right) && TraceBelow(below) && TraceLeft(left))
                {
                    grid[rowIdx][colIdx] = '7';
                    changeCount++;
                }

                if (TraceAbove(above) && !TraceRight(right) && !TraceBelow(below) && TraceLeft(left))
                {
                    grid[rowIdx][colIdx] = 'J';
                    changeCount++;
                }

                // Only two possible connections in general
                if (ConnectsAbove(above) && !ConnectsRight(right) && ConnectsBelow(below) && !ConnectsLeft(left))
                {
                    grid[rowIdx][colIdx] = '|';
                    changeCount++;
                }

                if (!ConnectsAbove(above) && ConnectsRight(right) && !ConnectsBelow(below) && ConnectsLeft(left))
                {
                    grid[rowIdx][colIdx] = '-';
                    changeCount++;
                }

                if (ConnectsAbove(above) && ConnectsRight(right) && !ConnectsBelow(below) && !ConnectsLeft(left))
                {
                    grid[rowIdx][colIdx] = 'L';
                    changeCount++;
                }

                if (!ConnectsAbove(above) && ConnectsRight(right) && ConnectsBelow(below) && !ConnectsLeft(left))
                {
                    grid[rowIdx][colIdx] = 'F';
                    changeCount++;
                }

                if (!ConnectsAbove(above) && !ConnectsRight(right) && ConnectsBelow(below) && ConnectsLeft(left))
                {
                    grid[rowIdx][colIdx] = '7';
                    changeCount++;
                }

                if (ConnectsAbove(above) && !ConnectsRight(right) && !ConnectsBelow(below) && ConnectsLeft(left))
                {
                    grid[rowIdx][colIdx] = 'J';
                    changeCount++;
                }
            }
        }

        return;

        bool TraceAbove(char? above)
        {
            return above is '|' or 'F' or '7';
        }

        bool TraceRight(char? right)
        {
            return right is '-' or '7' or 'J';
        }

        bool TraceBelow(char? below)
        {
            return below is '|' or 'L' or 'J';
        }

        bool TraceLeft(char? left)
        {
            return left is '-' or 'F' or 'L';
        }

        bool ConnectsAbove(char? above)
        {
            return above is '.' or '|' or 'F' or '7';
        }

        bool ConnectsRight(char? right)
        {
            return right is '.' or '-' or '7' or 'J';
        }

        bool ConnectsBelow(char? below)
        {
            return below is '.' or '|' or 'L' or 'J';
        }

        bool ConnectsLeft(char? left)
        {
            return left is '.' or '-' or 'F' or 'L';
        }
    }

    private static long TotalMainboardCost(Grid grid)
    {
        var sum = 0L;
        foreach (var (rowIdx, colIdx) in grid)
        {
            var baseValue = grid.CharAt(rowIdx, colIdx) switch
            {
                '#' or '.' => 0,
                '|' => 2,
                '-' => 3,
                'F' => 5,
                '7' => 7,
                'L' => 11,
                'J' => 13,
                _ => throw new ArgumentException()
            };

            var positionFactor = 1 + rowIdx + colIdx * 1000;

            sum += baseValue * positionFactor;
        }

        return sum;
    }
}
