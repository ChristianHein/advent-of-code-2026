using System.Text.RegularExpressions;

namespace AdventOfCode2026.Day05;

public class Puzzle(string[] input) : BasePuzzle(input)
{
    public override int Number => 5;

    private readonly record struct Button(string Repr, ButtonType ButtonType, int? A = null, int? B = null)
    {
        public override string ToString()
        {
            return Repr;
        }
    }

    private enum ButtonType
    {
        ReplaceWith = 0,
        MultiplyBy = 1,
        DivideBy = 2,
        ReplaceDigitWithDigit = 3,
        ToOctal = 4,
        Backspace = 5
    }

    private enum Condition
    {
        AtMostThreeInstructions,
        AtMostFourDigits
    }

    public override string Part1Solution()
    {
        var buttons = ParseInput();
        return PossibleNumbers(buttons, Condition.AtMostThreeInstructions)
            .Sum()
            .ToString();
    }

    public override string Part2Solution()
    {
        var buttons = ParseInput();
        return PossibleNumbers(buttons, Condition.AtMostFourDigits)
            .Sum()
            .ToString();
    }

    private List<Button> ParseInput()
    {
        var buttons = new List<Button>();
        var matches = Regex.Matches(Input[0], @"\[.*?\]");

        foreach (Match match in matches)
        {
            if (Regex.IsMatch(match.Value, @"\[(\d+)\]"))
            {
                var arg = int.Parse(match.Value[1..^1]);
                buttons.Add(new Button(match.Value, ButtonType.ReplaceWith, arg));
            }
            else if (Regex.IsMatch(match.Value, @"\[\*(\d+)\]"))
            {
                var arg = int.Parse(match.Value[2..^1]);
                buttons.Add(new Button(match.Value, ButtonType.MultiplyBy, arg));
            }
            else if (Regex.IsMatch(match.Value, @"\[/(\d+)\]"))
            {
                var arg = int.Parse(match.Value[2..^1]);
                buttons.Add(new Button(match.Value, ButtonType.DivideBy, arg));
            }
            else if (Regex.IsMatch(match.Value, @"\[(\d+)->(\d+)\]"))
            {
                var args = match.Value[1..^1].Split("->", 2).Select(int.Parse).ToArray();
                buttons.Add(new Button(match.Value, ButtonType.ReplaceDigitWithDigit, args[0], args[1]));
            }
            else
                switch (match.Value)
                {
                    case "[oct]":
                        buttons.Add(new Button(match.Value, ButtonType.ToOctal));
                        break;
                    case "[bksp]":
                        buttons.Add(new Button(match.Value, ButtonType.Backspace));
                        break;
                }
        }

        return buttons;
    }

    private static int PressButtonSequence(int start, IEnumerable<Button> sequence)
    {
        var val = start;
        foreach (var instruction in sequence)
        {
            switch (instruction.ButtonType)
            {
                case ButtonType.ReplaceWith:
                    val = int.Parse(val.ToString() + instruction.A!.Value);
                    break;
                case ButtonType.MultiplyBy:
                    val *= instruction.A!.Value;
                    break;
                case ButtonType.DivideBy:
                    val /= instruction.A!.Value;
                    break;
                case ButtonType.ReplaceDigitWithDigit:
                    var digitA = instruction.A!.Value.ToString();
                    var digitB = instruction.B!.Value.ToString();
                    val = int.Parse(val.ToString().Replace(digitA, digitB));
                    break;
                case ButtonType.ToOctal:
                    val = int.Parse(Convert.ToString(val, 8));
                    break;
                case ButtonType.Backspace:
                    var backspaced = val.ToString()[..^1];
                    if (backspaced == "")
                    {
                        backspaced = "0";
                    }

                    val = int.Parse(backspaced);
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        return val;
    }

    private static HashSet<int> PossibleNumbers(List<Button> buttons, Condition condition)
    {
        var visited = new HashSet<int>();
        var stack = new Stack<(List<Button> nextInstrs, int prevVal)>();

        stack.Push(([], 0));

        while (stack.Count > 0)
        {
            var curr = stack.Pop();

            if (condition == Condition.AtMostThreeInstructions && curr.nextInstrs.Count > 3)
            {
                continue;
            }

            var nextVal = PressButtonSequence(start: 0, curr.nextInstrs);

            if (condition == Condition.AtMostFourDigits && nextVal > 9999)
            {
                continue;
            }

#if false
            if (!visited.Contains(nextVal))
            {
                Console.WriteLine(nextVal + ": " + string.Join("", curr.nextInstrs));
            }
#endif

            if (!visited.Add(nextVal))
            {
                // Only abandon search path if the button press count is unbounded.
                // Example: We should not skip [9][9] even though [bksp][9][9] was already visited and both result in
                // 99. The shorter sequence can continue to create new unvisited numbers with the same button count as
                // the longer sequence.
                if (condition != Condition.AtMostThreeInstructions)
                {
                    continue;
                }
            }

            foreach (var instruction in buttons)
            {
                stack.Push(([.. curr.nextInstrs, instruction], nextVal));
            }
        }

        return visited;
    }
}
