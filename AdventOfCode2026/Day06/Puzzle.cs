using System.Diagnostics;

namespace AdventOfCode2026.Day06;

public class Puzzle(
    string[] input,
    string[]? part2Anchors,
    int? part2TargetId) : BasePuzzle(input)
{
    public override int Number => 6;

    private Dictionary<int, HashSet<int>> ParseInput()
    {
        return Input.Select(x => (
                int.Parse(x.Split("-")[0]),
                x.Split("-")[1].Split(",").Select(int.Parse).ToHashSet()))
            .ToDictionary();
    }

    public override string Part1Solution()
    {
        var map = ParseInput();
        CompleteMapWithAllConnections(map);
        var grid = CreateGridFromMap(map);
        return GetMiddleId(grid).ToString();
    }

    public override string Part2Solution()
    {
        var map = ParseInput();
        var anchors = ParseAlignmentCoords();
        CompleteMapWithAllConnections(map);
        var grid = CreateGridFromMap(map);

        // "2D Affine Transformation via Barycentric Coordinates (or Change of Basis)"

        var id1Anchor = anchors[0];
        var id2Anchor = anchors[1];
        var id3Anchor = anchors[2];

        var id1Coords = GetCoordsForId(grid, 1);
        var id2Coords = GetCoordsForId(grid, 2);
        var id3Coords = GetCoordsForId(grid, 3);

        (int rowDelta, int colDelta) oldId1ToId2Translation =
            (id2Coords.row - id1Coords.row, id2Coords.col - id1Coords.col);
        (int rowDelta, int colDelta) oldId1ToId3Translation =
            (id3Coords.row - id1Coords.row, id3Coords.col - id1Coords.col);

        (int rowDelta, int colDelta) newId1ToId2Translation =
            (id2Anchor.row - id1Anchor.row, id2Anchor.col - id1Anchor.col);
        (int rowDelta, int colDelta) newId1ToId3Translation =
            (id3Anchor.row - id1Anchor.row, id3Anchor.col - id1Anchor.col);

        var determinant = oldId1ToId2Translation.rowDelta * oldId1ToId3Translation.colDelta -
                          oldId1ToId3Translation.rowDelta * oldId1ToId2Translation.colDelta;

        var a = (newId1ToId2Translation.rowDelta * oldId1ToId3Translation.colDelta -
                 newId1ToId3Translation.rowDelta * oldId1ToId2Translation.colDelta) / determinant;
        var b = (-newId1ToId2Translation.rowDelta * oldId1ToId3Translation.rowDelta +
                 newId1ToId3Translation.rowDelta * oldId1ToId2Translation.rowDelta) / determinant;
        var c = (newId1ToId2Translation.colDelta * oldId1ToId3Translation.colDelta -
                 newId1ToId3Translation.colDelta * oldId1ToId2Translation.colDelta) / determinant;
        var d = (-newId1ToId2Translation.colDelta * oldId1ToId3Translation.rowDelta +
                 newId1ToId3Translation.colDelta * oldId1ToId2Translation.rowDelta) / determinant;

        var targetIdCoords = GetCoordsForId(grid, part2TargetId!.Value);
        var transformedCoords = (
            a * (targetIdCoords.row - id1Coords.row) + b * (targetIdCoords.col - id1Coords.col) + id1Anchor.row,
            c * (targetIdCoords.row - id1Coords.row) + d * (targetIdCoords.col - id1Coords.col) + id1Anchor.col
        );

        return transformedCoords.Item1 + "," + transformedCoords.Item2;
    }

    private static int GetMiddleId(List<List<int>> grid)
    {
        var rows = grid.Count;
        var cols = rows;
        return grid[rows / 2][cols / 2];
    }

    private static List<List<int>> CreateGridFromMap(Dictionary<int, HashSet<int>> map)
    {
        var rowCount = Convert.ToInt32(Math.Sqrt(map.Count));
        var colCount = rowCount;

        var grid = new List<List<int>>(rowCount);
        for (var i = 0; i < rowCount; i++)
        {
            grid.Add(new List<int>(colCount));
        }

        for (var i = 0; i < colCount; i++)
        {
            for (var j = 0; j < rowCount; j++)
            {
                grid[j].Add(-1);
            }
        }

        var cornerLight = map.First(x => x.Value.Count == 2);
        grid[0][0] = cornerLight.Key;
        grid[0][1] = cornerLight.Value.ElementAt(0);
        grid[1][0] = cornerLight.Value.ElementAt(1);

        var nextCells = new Queue<(int row, int col)>();
        nextCells.Enqueue((1, 1));
        nextCells.Enqueue((0, 2));
        nextCells.Enqueue((2, 0));

        while (nextCells.Count > 0)
        {
            var nextCell = nextCells.Dequeue();
            var light = grid[nextCell.row][nextCell.col];
            if (light != -1)
            {
                continue;
            }

            var neighborCells = NeighborCells(nextCell, grid, map, rowCount, colCount);

            HashSet<int>? possibleIds = null;
            foreach (var neighborCell in neighborCells)
            {
                if (neighborCell.val != -1)
                {
                    var unusedConnections = neighborCell.connections
                        .Except(
                            NeighborCells(neighborCell.coords, grid, map, rowCount, colCount)
                                .Select(x => x.val))
                        .ToList();
                    if (possibleIds == null)
                    {
                        possibleIds = [.. unusedConnections];
                    }
                    else
                    {
                        possibleIds = [.. possibleIds.Intersect(unusedConnections)];
                    }
                }
            }

            Debug.Assert(possibleIds != null);

            if (possibleIds.Count == 1)
            {
                grid[nextCell.row][nextCell.col] = possibleIds.First();
                foreach (var (coords, _, _) in neighborCells.Where(x => x.val == -1))
                {
                    nextCells.Enqueue(coords);
                }
            }
            else
            {
                nextCells.Enqueue(nextCell);
            }
        }

        return grid;
    }

    private static List<((int row, int col) coords, int val, HashSet<int> connections)> NeighborCells(
        (int row, int col) nextCell, List<List<int>> grid, Dictionary<int, HashSet<int>> map, int rowCount,
        int colCount)
    {
        var neighborCells = new List<((int row, int col) coords, int val, HashSet<int> connections)>();

        if (nextCell.row > 0)
        {
            (int row, int col) neighborCell = (nextCell.row - 1, nextCell.col);
            var val = grid[neighborCell.row][neighborCell.col];
            neighborCells.Add((neighborCell, val, val != -1 ? map[val] : []));
        }

        if (nextCell.col < colCount - 1)
        {
            (int row, int col) neighborCell = (nextCell.row, nextCell.col + 1);
            var val = grid[neighborCell.row][neighborCell.col];
            neighborCells.Add((neighborCell, val, val != -1 ? map[val] : []));
        }

        if (nextCell.row < rowCount - 1)
        {
            (int row, int col) neighborCell = (nextCell.row + 1, nextCell.col);
            var val = grid[neighborCell.row][neighborCell.col];
            neighborCells.Add((neighborCell, val, val != -1 ? map[val] : []));
        }

        if (nextCell.col > 0)
        {
            (int row, int col) neighborCell = (nextCell.row, nextCell.col - 1);
            var val = grid[neighborCell.row][neighborCell.col];
            neighborCells.Add((neighborCell, val, val != -1 ? map[val] : []));
        }

        return neighborCells;
    }

    private static void CompleteMapWithAllConnections(Dictionary<int, HashSet<int>> map)
    {
        foreach (var (id1, connections) in map.ToList())
        {
            foreach (var id2 in connections)
            {
                if (!map.TryGetValue(id2, out var cons))
                {
                    cons = [];
                    map.Add(id2, cons);
                }

                cons.Add(id1);
            }
        }
    }

    private List<(int row, int col)> ParseAlignmentCoords()
    {
        return
        [
            .. part2Anchors!
                .Select(x => x.Split(',', 2).Select(int.Parse).ToArray())
                .Select<int[], (int row, int col)>(x => (x[0], x[1]))
        ];
    }

    private static (int row, int col) GetCoordsForId(List<List<int>> grid, int id)
    {
        var rowCount = grid.Count;
        var colCount = rowCount;
        for (var rowIdx = 0; rowIdx < rowCount; rowIdx++)
        {
            for (var colIdx = 0; colIdx < colCount; colIdx++)
            {
                if (grid[rowIdx][colIdx] == id)
                {
                    return (rowIdx, colIdx);
                }
            }
        }

        throw new ArgumentException();
    }
}
