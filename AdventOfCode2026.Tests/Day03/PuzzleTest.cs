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
        // @formatter:off
        var puzzle1 = new Puzzle(_exampleInput1); Assert.That(puzzle1.Part1Solution(), Is.EqualTo("1"));
        var puzzle2 = new Puzzle(_exampleInput2); Assert.That(puzzle2.Part1Solution(), Is.EqualTo("1"));
        var puzzle3 = new Puzzle(_exampleInput3); Assert.That(puzzle3.Part1Solution(), Is.EqualTo("1"));
        var puzzle4 = new Puzzle(_exampleInput4); Assert.That(puzzle4.Part1Solution(), Is.EqualTo("1"));
        var puzzle5 = new Puzzle(_exampleInput5); Assert.That(puzzle5.Part1Solution(), Is.EqualTo("2"));
        var puzzle6 = new Puzzle(_exampleInput6); Assert.That(puzzle6.Part1Solution(), Is.EqualTo("2"));
        var puzzle7 = new Puzzle(_exampleInput7); Assert.That(puzzle7.Part1Solution(), Is.EqualTo("2"));
        var puzzle8 = new Puzzle(_exampleInput8); Assert.That(puzzle8.Part1Solution(), Is.EqualTo("2"));
        var puzzle9 = new Puzzle(_exampleInput9); Assert.That(puzzle9.Part1Solution(), Is.EqualTo("5"));
        var puzzle10 = new Puzzle(_exampleInput10); Assert.That(puzzle10.Part1Solution(), Is.EqualTo("30"));
        // @formatter:on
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
        // @formatter:off
        var puzzle1 = new Puzzle(_exampleInput11); Assert.That(puzzle1.Part2Solution(), Is.EqualTo("1"));
        var puzzle2 = new Puzzle(_exampleInput12); Assert.That(puzzle2.Part2Solution(), Is.EqualTo("1"));
        var puzzle3 = new Puzzle(_exampleInput13); Assert.That(puzzle3.Part2Solution(), Is.EqualTo("1"));
        var puzzle4 = new Puzzle(_exampleInput14); Assert.That(puzzle4.Part2Solution(), Is.EqualTo("1"));
        var puzzle5 = new Puzzle(_exampleInput15); Assert.That(puzzle5.Part2Solution(), Is.EqualTo("6"));
        var puzzle6 = new Puzzle(_exampleInput16); Assert.That(puzzle6.Part2Solution(), Is.EqualTo("6"));
        var puzzle7 = new Puzzle(_exampleInput17); Assert.That(puzzle7.Part2Solution(), Is.EqualTo("5"));
        var puzzle8 = new Puzzle(_exampleInput18); Assert.That(puzzle8.Part2Solution(), Is.EqualTo("196"));
        // @formatter:on
    }

    [Test]
    public void UseRealInput_Part2Solution_IsCorrect()
    {
        var puzzle = new Puzzle(_realInput);
        Assert.That(puzzle.Part2Solution(), Is.EqualTo("906"));
    }
}
