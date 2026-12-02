using AdventOfCode2026.Day02;

namespace AdventOfCode2026.Test.Day02;

[TestFixture]
[TestOf(typeof(Puzzle))]
public class PuzzleTest
{
    private readonly string[] _realInput = File.ReadAllLines("Day02/input");

    [Test]
    public void UseExampleInput_Part1SolutionCorrect()
    {
        var puzzle1 = new Puzzle(["roygbv"]);
        Assert.That(puzzle1.Part1Solution(), Is.EqualTo("11"));

        var puzzle2 = new Puzzle(["vbgyor"]);
        Assert.That(puzzle2.Part1Solution(), Is.EqualTo("30"));

        var puzzle3 = new Puzzle(["vvvvvv"]);
        Assert.That(puzzle3.Part1Solution(), Is.EqualTo("35"));
    }

    [Test]
    public void UseRealInput_Part1Solution_IsCorrect()
    {
        var puzzle = new Puzzle(_realInput);
        Assert.That(puzzle.Part1Solution(), Is.EqualTo("3600"));
    }

    [Test]
    public void UseExampleInput_Part2SolutionCorrect()
    {
        var puzzle1 = new Puzzle(["rybryb"]);
        Assert.That(puzzle1.Part2Solution(), Is.EqualTo("32"));

        var puzzle2 = new Puzzle(["vrvbvg"]);
        Assert.That(puzzle2.Part2Solution(), Is.EqualTo("33"));

        var puzzle3 = new Puzzle(["groovyyoyo"]);
        Assert.That(puzzle3.Part2Solution(), Is.EqualTo("55"));

        var puzzle4 = new Puzzle(["roygbvroygbvroygbv"]);
        Assert.That(puzzle4.Part2Solution(), Is.EqualTo("103"));
    }

    [Test]
    public void UseRealInput_Part2Solution_IsCorrect()
    {
        var puzzle = new Puzzle(_realInput);
        Assert.That(puzzle.Part2Solution(), Is.EqualTo("5911"));
    }
}
