using System.Collections;

namespace AdventOfCode2026.Day09;

public record struct Coords(int Row, int Col);

public class Grid : IEnumerable<Coords>
{
    private readonly List<List<char>> _tiles;

    public bool IsEmpty => _height == 0 || _width == 0;
    private readonly int _height;
    private readonly int _width;

    public List<char> this[int i] => _tiles[i];

    public Grid(string[] input)
    {
        _tiles = [];
        foreach (var line in input)
        {
            _tiles.Add([.. line.ToCharArray()]);
        }

        _height = _tiles.Count;
        _width = _height > 0 ? _tiles[0].Count : 0;
    }

    public char? CharAt(int rowIdx, int colIdx)
    {
        if (rowIdx >= 0 && rowIdx < _height &&
            colIdx >= 0 && colIdx < _width)
        {
            return _tiles[rowIdx][colIdx];
        }

        return null;
    }

    public char? Above(int rowIdx, int colIdx)
    {
        return CharAt(rowIdx - 1, colIdx);
    }

    public char? Right(int rowIdx, int colIdx)
    {
        return CharAt(rowIdx, colIdx + 1);
    }

    public char? Below(int rowIdx, int colIdx)
    {
        return CharAt(rowIdx + 1, colIdx);
    }

    public char? Left(int rowIdx, int colIdx)
    {
        return CharAt(rowIdx, colIdx - 1);
    }

    public IEnumerator<Coords> GetEnumerator()
    {
        for (var rowIdx = 0; rowIdx < _height; rowIdx++)
        {
            for (var colIdx = 0; colIdx < _width; colIdx++)
            {
                yield return new Coords(rowIdx, colIdx);
            }
        }
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    public override string ToString()
    {
        return string.Join('\n', _tiles.Select(row => string.Join(string.Empty, row)));
    }
}
