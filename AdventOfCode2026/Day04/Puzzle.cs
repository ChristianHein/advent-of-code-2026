using System.Collections;
using System.Runtime.InteropServices.JavaScript;

namespace AdventOfCode2026.Day04;

public class Puzzle(string[] input) : BasePuzzle(input)
{
    public override int Number => 4;

    private static readonly List<char> Colors = ['r', 'o', 'y', 'g', 'b', 'v'];
    private const char AnyColor = '?';

    private List<List<char>> ParseInput()
    {
        return [.. Input.Select(line => line.ToCharArray().ToList())];
    }

    public override string Part1Solution()
    {
        var barcodes = ParseInput();
        return barcodes
            .Sum(MinimumRequiredInstructions)
            .ToString();
    }

    public override string Part2Solution()
    {
        var barcodes = ParseInput();
        var veryLongBarcode = barcodes.Aggregate((last, curr) => [.. last, .. curr]);
        return MinimumRequiredInstructions(veryLongBarcode).ToString();
    }

    private static int MinimumRequiredInstructions(List<char> barcode)
    {
        if (barcode.Count == 0)
        {
            return 0;
        }

        for (var instructionCount = 1; instructionCount <= barcode.Count; instructionCount++)
        {
            var instructions = barcode[..instructionCount];
            var possibleInstructionSets = GeneratePossibleInstructionSets(instructions, barcode);
            foreach (var possibleInstructions in possibleInstructionSets)
            {
                if (DoInstructionsRecreateBarcode(possibleInstructions, barcode))
                {
                    return instructionCount;
                }
            }
        }

        return barcode.Count;
    }

    private static List<List<char>> GeneratePossibleInstructionSets(List<char> instructions, List<char> barcode)
    {
        if (instructions.Count == 0)
        {
            return [];
        }

        List<List<char>> list = [instructions];

        while (list.Any(xs => xs.Contains(AnyColor))) // Could also be `All` - `Any` is quicker
        {
            var indexOfAnyColor = list.First().IndexOf(AnyColor);

            var newList = new List<List<char>>();
            foreach (var xs in list)
            {
                char? possibleChar = AnyColor;
                for (var idx = indexOfAnyColor; idx < barcode.Count; idx += list.First().Count)
                {
                    var c = barcode[idx];

                    if (c == AnyColor)
                    {
                        continue;
                    }

                    if (possibleChar == AnyColor)
                    {
                        possibleChar = c;
                        continue;
                    }

                    if (possibleChar != c)
                    {
                        possibleChar = null;
                        break;
                    }
                }

                if (possibleChar == null)
                {
                    continue;
                }

                if (possibleChar == AnyColor)
                {
                    newList.Add(new List<char>(xs) { [indexOfAnyColor] = Colors.First() }); // Any color will do
                }
                else
                {
                    newList.Add(new List<char>(xs) { [indexOfAnyColor] = possibleChar.Value });
                }
            }

            list = newList;
        }

        return list;
    }

    private static bool DoInstructionsRecreateBarcode(List<char> instructions, List<char> barcode)
    {
        var i = 0;
        foreach (var color in barcode)
        {
            if (color != AnyColor)
            {
                if (color != instructions[i])
                {
                    return false;
                }
            }

            i++;
            if (i == instructions.Count)
            {
                i = 0;
            }
        }

        return true;
    }
}
