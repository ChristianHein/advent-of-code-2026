using System.Diagnostics;

namespace AdventOfCode2026.Day03;

public class Puzzle(string[] input) : BasePuzzle(input)
{
    public override int Number => 3;

    private List<List<char>> ParseInput()
    {
        return [.. Input.Select(line => line.ToCharArray().ToList())];
    }

    private record struct Position(int Row, int Col);

    public override string Part1Solution()
    {
        var map = ParseInput();

        const int minSquareWidth = 2;
        var rowCount = map.Count;
        var colCount = map[0].Count;

        var treeSquaresCount = 0;
        for (var row = 0; row < rowCount - minSquareWidth + 1; row++)
        {
            for (var col = 0; col < colCount - minSquareWidth + 1; col++)
            {
                for (var width = minSquareWidth; width < Math.Min(rowCount - row + 1, colCount - col + 1); width++)
                {
                    if (HasTreesInAllCorners(map,
                            new Position(row, col),
                            new Position(row, col + width - 1),
                            new Position(row + width - 1, col + width - 1),
                            new Position(row + width - 1, col)))
                    {
                        treeSquaresCount++;
                    }
                }
            }
        }

        return treeSquaresCount.ToString();
    }

    public override string Part2Solution()
    {
        var map = ParseInput();

        var rowCount = map.Count;
        var colCount = map[0].Count;
        const int minSquareWidth = 2;

        var treeSquaresCount = 0;
        for (var row = 0; row < rowCount - minSquareWidth + 1; row++)
        {
            for (var col = 0; col < colCount - minSquareWidth + 1; col++)
            {
                for (var width = minSquareWidth; width < Math.Min(rowCount - row + 1, colCount - col + 1); width++)
                {
                    treeSquaresCount += NumberOfRotationsWithTreesInAllCorners(map,
                        new Position(row, col),
                        new Position(row, col + width - 1),
                        new Position(row + width - 1, col + width - 1),
                        new Position(row + width - 1, col));
                }
            }
        }

        return treeSquaresCount.ToString();
    }

    private static bool HasTreesInAllCorners(List<List<char>> map,
        Position topLeft, Position topRight, Position bottomRight, Position bottomLeft)
    {
        return map[topLeft.Row][topLeft.Col] == '#' &&
               map[topRight.Row][topRight.Col] == '#' &&
               map[bottomRight.Row][bottomRight.Col] == '#' &&
               map[bottomLeft.Row][bottomLeft.Col] == '#';
    }

    private static int NumberOfRotationsWithTreesInAllCorners(List<List<char>> map,
        Position topLeft, Position topRight, Position bottomRight, Position bottomLeft)
    {
        Debug.Assert(topRight.Col - topLeft.Col == bottomLeft.Row - topLeft.Row);
        var maxRotation = topRight.Col - topLeft.Col - 1;

        var count = 0;
        for (var rotation = 0; rotation <= maxRotation; rotation++)
        {
            if (HasTreesInAllCorners(map,
                    topLeft with { Col = topLeft.Col + rotation },
                    topRight with { Row = topRight.Row + rotation },
                    bottomRight with { Col = bottomRight.Col - rotation },
                    bottomLeft with { Row = bottomLeft.Row - rotation }))
            {
                count++;
            }
        }

        return count;
    }
}
