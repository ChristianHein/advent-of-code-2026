using System.Diagnostics.CodeAnalysis;
using AdventOfCode2026.Day02;

namespace AdventOfCode2026.Test.Day02;

[TestFixture]
[TestOf(typeof(Puzzle))]
public class PuzzleTest
{
    private readonly string[] _realInput = File.ReadAllLines("Day02/input");

    [Test]
    [SuppressMessage("ReSharper", "StringLiteralTypo")]
    public void UseExampleInput_Part1SolutionCorrect()
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That(new Puzzle(["roygbv"]).Part1Solution(), Is.EqualTo("11"));
            Assert.That(new Puzzle(["vbgyor"]).Part1Solution(), Is.EqualTo("30"));
            Assert.That(new Puzzle(["vvvvvv"]).Part1Solution(), Is.EqualTo("35"));
        }
    }

    [Test]
    public void UseRealInput_Part1Solution_IsCorrect()
    {
        var puzzle = new Puzzle(_realInput);
        Assert.That(puzzle.Part1Solution(), Is.EqualTo("3600"));
    }

    [Test]
    [SuppressMessage("ReSharper", "StringLiteralTypo")]
    public void UseExampleInput_Part2SolutionCorrect()
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That(new Puzzle(["rybryb"]).Part2Solution(), Is.EqualTo("32"));
            Assert.That(new Puzzle(["vrvbvg"]).Part2Solution(), Is.EqualTo("33"));
            Assert.That(new Puzzle(["groovyyoyo"]).Part2Solution(), Is.EqualTo("55"));
            Assert.That(new Puzzle(["roygbvroygbvroygbv"]).Part2Solution(), Is.EqualTo("103"));
        }
    }

    [Test]
    public void UseRealInput_Part2Solution_IsCorrect()
    {
        var puzzle = new Puzzle(_realInput);
        Assert.That(puzzle.Part2Solution(), Is.EqualTo("5911"));
    }
}
