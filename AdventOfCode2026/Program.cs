using System.Diagnostics;
using AdventOfCode2026;

PrintDay1Solution();
PrintDay2Solution();
PrintDay3Solution();
PrintDay4Solution();
PrintDay5Solution();
PrintDay6Solution();
//PrintDay7Solution();
PrintDay8Solution();
//PrintDay9Solution();
return;

static void PrintDay1Solution()
{
    var puzzle = new AdventOfCode2026.Day01.Puzzle(File.ReadAllLines("Day01/input"));
    Console.WriteLine(FormatDaySolutions(puzzle));
}

static void PrintDay2Solution()
{
    var puzzle = new AdventOfCode2026.Day02.Puzzle(File.ReadAllLines("Day02/input"));
    Console.WriteLine(FormatDaySolutions(puzzle));
}

static void PrintDay3Solution()
{
    var puzzle = new AdventOfCode2026.Day03.Puzzle(File.ReadAllLines("Day03/input"));
    Console.WriteLine(FormatDaySolutions(puzzle));
}

static void PrintDay4Solution()
{
    var puzzle = new AdventOfCode2026.Day04.Puzzle(File.ReadAllLines("Day04/input"));
    Console.WriteLine(FormatDaySolutions(puzzle));
}

static void PrintDay5Solution()
{
    var puzzle = new AdventOfCode2026.Day05.Puzzle(File.ReadAllLines("Day05/input"));
    Console.WriteLine(FormatDaySolutions(puzzle));
}

static void PrintDay6Solution()
{
    var puzzle = new AdventOfCode2026.Day06.Puzzle(File.ReadAllLines("Day06/input"),
        ["47,30", "29,59", "56,35"], 2026);
    Console.WriteLine(FormatDaySolutions(puzzle));
}

static void PrintDay7Solution()
{
    var puzzle = new AdventOfCode2026.Day07.Puzzle(File.ReadAllLines("Day07/input"));
    Console.WriteLine(FormatDaySolutions(puzzle));
}

static void PrintDay8Solution()
{
    var puzzle = new AdventOfCode2026.Day08.Puzzle(File.ReadAllLines("Day08/input"));
    Console.WriteLine(FormatDaySolutions(puzzle));
}

static void PrintDay9Solution()
{
    var puzzle = new AdventOfCode2026.Day09.Puzzle(File.ReadAllLines("Day09/input"));
    Console.WriteLine(FormatDaySolutions(puzzle));
}

static string FormatDaySolutions(BasePuzzle puzzle, bool printExecutionTimes = true)
{
    var watch1 = Stopwatch.StartNew();
    var part1Solution = puzzle.Part1Solution();
    var part1ElapsedMs = watch1.ElapsedMilliseconds;

    var watch2 = Stopwatch.StartNew();
    var part2Solution = puzzle.Part2Solution();
    var part2ElapsedMs = watch2.ElapsedMilliseconds;

    var output = $"Day {puzzle.Number:00}{Environment.NewLine}";

    output += $"  Part 1 solution: '{part1Solution}'";
    if (printExecutionTimes)
    {
        output += $"\t\t(execution time: {part1ElapsedMs} ms)";
    }

    output += Environment.NewLine;

    output += $"  Part 2 solution: '{part2Solution}'";
    if (printExecutionTimes)
    {
        output += $"\t\t(execution time: {part2ElapsedMs} ms)";
    }

    output += Environment.NewLine;

    return output;
}
