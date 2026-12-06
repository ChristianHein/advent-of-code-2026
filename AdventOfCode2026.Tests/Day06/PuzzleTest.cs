using AdventOfCode2026.Day06;

namespace AdventOfCode2026.Test.Day06;

[TestFixture]
[TestOf(typeof(Puzzle))]
public class PuzzleTest
{
    private readonly string[] _realInput = File.ReadAllLines("Day06/input");

    private readonly string[] _exampleInput =
    [
        "7-8",
        "6-9,8",
        "1-4,6",
        "5-7,6,2",
        "9-2,4",
        "3-1",
        "8-3"
    ];

    [Test]
    public void UseExampleInput_Part1SolutionCorrect()
    {
        var puzzle = new Puzzle(_exampleInput, null, null);
        Assert.That(puzzle.Part1Solution(), Is.EqualTo("6"));
    }

    [Test]
    public void UseRealInput_Part1Solution_IsCorrect()
    {
        var puzzle = new Puzzle(_realInput, null, null);
        Assert.That(puzzle.Part1Solution(), Is.EqualTo("1552"));
    }

    [Test]
    public void UseExampleInput_Part2SolutionCorrect()
    {
        var puzzle = new Puzzle(_exampleInput, ["11,20", "10,22", "12,20"], 7);
        Assert.That(puzzle.Part2Solution(), Is.EqualTo("12,22"));
    }

    [Test]
    public void UseRealInput_Part2Solution_IsCorrect()
    {
        var puzzle = new Puzzle(_realInput, ["47,30", "29,59", "56,35"], 2026);
        Assert.That(puzzle.Part2Solution(), Is.EqualTo("28,53"));
    }
}
