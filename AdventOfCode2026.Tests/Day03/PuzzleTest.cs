using AdventOfCode2026.Day03;

namespace AdventOfCode2026.Test.Day03;

[TestFixture]
[TestOf(typeof(Puzzle))]
public class PuzzleTest
{
    private readonly string[] _realInput = File.ReadAllLines("Day03/input");

    private readonly string[] _exampleInput1 =
    [
        "#...#",
        ".....",
        ".....",
        ".....",
        "#...#"
    ];

    private readonly string[] _exampleInput2 =
    [
        ".#..#",
        ".....",
        ".....",
        ".#..#",
        "....."
    ];

    private readonly string[] _exampleInput3 =
    [
        ".....",
        ".....",
        ".##..",
        ".##..",
        "....."
    ];

    private readonly string[] _exampleInput4 =
    [
        "#.###",
        ".##.#",
        "##.##",
        ".#.#.",
        ".##.#"
    ];


    private readonly string[] _exampleInput5 =
    [
        "#..#",
        ".##.",
        ".##.",
        "#..#"
    ];

    private readonly string[] _exampleInput6 =
    [
        "#...#",
        ".....",
        "..#.#",
        ".....",
        "#.#.#"
    ];

    private readonly string[] _exampleInput7 =
    [
        "#...#..",
        ".......",
        "..#...#",
        ".......",
        "#...#..",
        ".......",
        "..#...#"
    ];

    private readonly string[] _exampleInput8 =
    [
        ".##..",
        ".##.#",
        ".....",
        "#.##.",
        "..##."
    ];

    private readonly string[] _exampleInput9 =
    [
        "#.#.#",
        ".....",
        "#.#.#",
        ".....",
        "#.#.#"
    ];

    private readonly string[] _exampleInput10 =
    [
        "#####",
        "#####",
        "#####",
        "#####",
        "#####"
    ];

    private readonly string[] _exampleInput11 =
    [
        "#...#",
        ".....",
        ".....",
        ".....",
        "#...#"
    ];

    private readonly string[] _exampleInput12 =
    [
        ".#...",
        "....#",
        ".....",
        "#....",
        "...#."
    ];

    private readonly string[] _exampleInput13 =
    [
        "..#..",
        ".....",
        "#...#",
        ".....",
        "..#.."
    ];

    private readonly string[] _exampleInput14 =
    [
        "....#..",
        ".......",
        "#......",
        ".......",
        "......#",
        ".......",
        "..#...."
    ];

    private readonly string[] _exampleInput15 =
    [
        "#..#..#",
        ".......",
        ".......",
        "#..#..#",
        ".......",
        ".......",
        "#..#..#"
    ];

    private readonly string[] _exampleInput16 =
    [
        "..#....",
        "....#..",
        ".#....#",
        "...#...",
        "#....#.",
        "..#....",
        "....#.."
    ];


    private readonly string[] _exampleInput17 =
    [
        "#.###",
        ".##.#",
        "##.##",
        ".#.#.",
        ".##.#"
    ];

    private readonly string[] _exampleInput18 =
    [
        "#######",
        "#######",
        "#######",
        "#######",
        "#######",
        "#######",
        "#######"
    ];

    [Test]
    public void UseExampleInput_Part1SolutionCorrect()
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That(new Puzzle(_exampleInput1).Part1Solution(), Is.EqualTo("1"));
            Assert.That(new Puzzle(_exampleInput2).Part1Solution(), Is.EqualTo("1"));
            Assert.That(new Puzzle(_exampleInput3).Part1Solution(), Is.EqualTo("1"));
            Assert.That(new Puzzle(_exampleInput4).Part1Solution(), Is.EqualTo("1"));
            Assert.That(new Puzzle(_exampleInput5).Part1Solution(), Is.EqualTo("2"));
            Assert.That(new Puzzle(_exampleInput6).Part1Solution(), Is.EqualTo("2"));
            Assert.That(new Puzzle(_exampleInput7).Part1Solution(), Is.EqualTo("2"));
            Assert.That(new Puzzle(_exampleInput8).Part1Solution(), Is.EqualTo("2"));
            Assert.That(new Puzzle(_exampleInput9).Part1Solution(), Is.EqualTo("5"));
            Assert.That(new Puzzle(_exampleInput10).Part1Solution(), Is.EqualTo("30"));
        }
    }

    [Test]
    public void UseRealInput_Part1Solution_IsCorrect()
    {
        var puzzle = new Puzzle(_realInput);
        Assert.That(puzzle.Part1Solution(), Is.EqualTo("275"));
    }

    [Test]
    public void UseExampleInput_Part2SolutionCorrect()
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That(new Puzzle(_exampleInput11).Part2Solution(), Is.EqualTo("1"));
            Assert.That(new Puzzle(_exampleInput12).Part2Solution(), Is.EqualTo("1"));
            Assert.That(new Puzzle(_exampleInput13).Part2Solution(), Is.EqualTo("1"));
            Assert.That(new Puzzle(_exampleInput14).Part2Solution(), Is.EqualTo("1"));
            Assert.That(new Puzzle(_exampleInput15).Part2Solution(), Is.EqualTo("6"));
            Assert.That(new Puzzle(_exampleInput16).Part2Solution(), Is.EqualTo("6"));
            Assert.That(new Puzzle(_exampleInput17).Part2Solution(), Is.EqualTo("5"));
            Assert.That(new Puzzle(_exampleInput18).Part2Solution(), Is.EqualTo("196"));
        }
    }

    [Test]
    public void UseRealInput_Part2Solution_IsCorrect()
    {
        var puzzle = new Puzzle(_realInput);
        Assert.That(puzzle.Part2Solution(), Is.EqualTo("906"));
    }
}
