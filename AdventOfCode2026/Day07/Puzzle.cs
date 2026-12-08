using System.Diagnostics;
using System.Net.Http.Headers;

namespace AdventOfCode2026.Day07;

public class Puzzle(string[] input) : BasePuzzle(input)
{
    public override int Number => 7;

    private abstract record Instruction
    {
        public record Exactly(int X, int Y) : Instruction;

        public record RelativeFrom(string Location, int XDelta, int YDelta) : Instruction;

        public record Between(string LocationA, string LocationB) : Instruction;
    }

    private Dictionary<string, Instruction> ParseInput()
    {
        var result = new Dictionary<string, Instruction>();
        foreach (var line in Input)
        {
            var location = line.Split(" is ", 2)[0];

            result.TryGetValue(location, out var existingInstruction);

            if (line.Contains(" is at "))
            {
                var x = line.Split("is at", 2)[1].Split(',', 2)[0];
                var y = line.Split("is at", 2)[1].Split(',', 2)[1];

                result.Remove(location);
                result.Add(location, new Instruction.Exactly(int.Parse(x), int.Parse(y)));
            }
            else if (line.Contains(" from "))
            {
                if (existingInstruction is Instruction.Exactly)
                {
                    continue;
                }

                var locationFrom = line.Split(" from ", 2)[1];
                var xDelta = line.Split(" is ", 2)[1].Split(" from ", 2)[0].Split(',', 2)[0];
                var yDelta = line.Split(" is ", 2)[1].Split(" from ", 2)[0].Split(',', 2)[1];

                result.Remove(location);
                result.Add(location,
                    new Instruction.RelativeFrom(locationFrom, int.Parse(xDelta), int.Parse(yDelta)));
            }
            else if (line.Contains(" is between "))
            {
                if (existingInstruction is Instruction.Exactly or Instruction.RelativeFrom)
                {
                    continue;
                }

                var betweenA = line.Split(" is between ", 2)[1].Split(" and ", 2)[0];
                var betweenB = line.Split(" is between ", 2)[1].Split(" and ", 2)[1];

                result.Remove(location);
                result.Add(location, new Instruction.Between(betweenA, betweenB));
            }
        }

        return result;
    }

    public override string Part1Solution()
    {
        var locationInstructions = ParseInput();
        var result = CoordinatesOf("SHOVEL", locationInstructions);
        return result.x + "," + result.y;
    }

    private static (int x, int y) CoordinatesOf(string location, Dictionary<string, Instruction> locationInstructions)
    {
        var startingInstruction = locationInstructions[location];
        if (startingInstruction is Instruction.Exactly(var x, var y))
        {
            return (x, y);
        }

        if (startingInstruction is Instruction.RelativeFrom(var locationFrom, var xDelta, var yDelta))
        {
            var origin = CoordinatesOf(locationFrom, locationInstructions);
            return (origin.x + xDelta, origin.y + yDelta);
        }

        if (startingInstruction is Instruction.Between(var locationA, var locationB))
        {
            var posA = CoordinatesOf(locationA, locationInstructions);
            var posB = CoordinatesOf(locationB, locationInstructions);
            var middleX = (posB.x + posA.x) / 2;
            var middleY = (posB.y + posA.y) / 2;
            return (middleX, middleY);
        }

        throw new ArgumentException();
    }

    public override string Part2Solution()
    {
        var locationInstructions = ParseInput2();
        CompleteMap(locationInstructions);
        var result = CoordinatesOf_alt_2("X", locationInstructions);
        return result.x + "," + result.y;
    }

    private List<KeyValuePair<string, Instruction>> ParseInput2()
    {
        var result = new List<KeyValuePair<string, Instruction>>();
        foreach (var line in Input)
        {
            var location = line.Split(" is ", 2)[0];

            if (line.Contains(" is at "))
            {
                var x = line.Split("is at", 2)[1].Split(',', 2)[0];
                var y = line.Split("is at", 2)[1].Split(',', 2)[1];

                result.Add(new KeyValuePair<string, Instruction>(
                    location,
                    new Instruction.Exactly(int.Parse(x), int.Parse(y))));
            }
            else if (line.Contains(" from "))
            {
                var locationFrom = line.Split(" from ", 2)[1];
                var xDelta = line.Split(" is ", 2)[1].Split(" from ", 2)[0].Split(',', 2)[0];
                var yDelta = line.Split(" is ", 2)[1].Split(" from ", 2)[0].Split(',', 2)[1];

                result.Add(new KeyValuePair<string, Instruction>(
                    location,
                    new Instruction.RelativeFrom(locationFrom, int.Parse(xDelta), int.Parse(yDelta))));
            }
            else if (line.Contains(" is between "))
            {
                var betweenA = line.Split(" is between ", 2)[1].Split(" and ", 2)[0];
                var betweenB = line.Split(" is between ", 2)[1].Split(" and ", 2)[1];

                result.Add(new KeyValuePair<string, Instruction>(
                    location,
                    new Instruction.Between(betweenA, betweenB)));
            }
        }

        return result;
    }

    private void CompleteMap(List<KeyValuePair<string, Instruction>> list)
    {
        var idx = 0;
        while (list.Count > 0)
        {
            var instr = list[idx];
            switch (instr.Value)
            {
                case Instruction.Exactly(var x, var y):
                {
                    Cache.TryAdd(instr.Key, (x, y));
                    list.RemoveAt(idx);
                    idx--;
                    break;
                }
                case Instruction.RelativeFrom(var locationFrom, var xDelta, var yDelta):
                {
                    if (Cache.TryGetValue(locationFrom, out var origin))
                    {
                        (int x, int y) pos = (origin.x + xDelta, origin.y + yDelta);
                        Cache.TryAdd(instr.Key, pos);
                        list.RemoveAt(idx);
                        idx--;
                    }
                    else if (Cache.TryGetValue(instr.Key, out var origin2))
                    {
                        (int x, int y) pos2 = (origin2.x - xDelta, origin2.y - yDelta);
                        Cache.TryAdd(locationFrom, pos2);
                        list.RemoveAt(idx);
                        idx--;
                    }

                    break;
                }
                case Instruction.Between(var locationA, var locationB):
                {
                    if (Cache.TryGetValue(locationA, out var posA) &&
                        Cache.TryGetValue(locationB, out var posB))
                    {
                        var middleX = (posB.x + posA.x) / 2;
                        var middleY = (posB.y + posA.y) / 2;
                        (int x, int y) pos = (middleX, middleY);
                        Cache.TryAdd(instr.Key, pos);
                        list.RemoveAt(idx);
                        idx--;
                    }
                    else if (Cache.TryGetValue(instr.Key, out var middle1) &&
                             Cache.TryGetValue(locationA, out var posA2))
                    {
                        var bX = 2 * middle1.x - posA2.x;
                        var bY = 2 * middle1.y - posA2.y;
                        (int x, int y) pos = (bX, bY);
                        Cache.TryAdd(instr.Key, pos);
                        list.RemoveAt(idx);
                        idx--;
                    }
                    else if (Cache.TryGetValue(instr.Key, out var middle2) &&
                             Cache.TryGetValue(locationB, out var posB2))
                    {
                        var aX = 2 * middle2.x - posB2.x;
                        var aY = 2 * middle2.y - posB2.y;
                        (int x, int y) pos = (aX, aY);
                        Cache.TryAdd(instr.Key, pos);
                        list.RemoveAt(idx);
                        idx--;
                    }

                    if (list.Any(x => x.Value is Instruction.Between between1 &&
                                      x.Key == instr.Key &&
                                      between1.LocationA == locationA &&
                                      between1.LocationB != locationB))
                    {
                        var betweens = list.Where(x => x.Value is Instruction.Between between1 &&
                                                       x.Key == instr.Key &&
                                                       between1.LocationA == locationA &&
                                                       between1.LocationB != locationB).ToList();
                        foreach (var between in betweens)
                        {
                            if (Cache.TryGetValue((between.Value as Instruction.Between)!.LocationB,
                                    out var duplicatePos))
                            {
                                Cache.TryAdd(locationB, duplicatePos);
                            }
                        }
                    }
                    else if (list.Any(x => x.Value is Instruction.Between between2 &&
                                           x.Key == instr.Key &&
                                           between2.LocationA != locationA &&
                                           between2.LocationB == locationB))
                    {
                        var betweens = list.Where(x => x.Value is Instruction.Between between2 &&
                                                       x.Key == instr.Key &&
                                                       between2.LocationA != locationA &&
                                                       between2.LocationB == locationB).ToList();
                        foreach (var between in betweens)
                        {
                            if (Cache.TryGetValue((between.Value as Instruction.Between)!.LocationA,
                                    out var duplicatePos))
                            {
                                Cache.TryAdd(locationA, duplicatePos);
                            }
                        }
                    }
                    else if (list.Any(x => x.Value is Instruction.Between between &&
                                           x.Key != instr.Key &&
                                           between.LocationA == locationA &&
                                           between.LocationB == locationB))
                    {
                        var betweens = list.Where(x => x.Value is Instruction.Between between &&
                                                       x.Key != instr.Key &&
                                                       between.LocationA == locationA &&
                                                       between.LocationB == locationB).ToList();
                        foreach (var between in betweens)
                        {
                            if (Cache.TryGetValue(between.Key, out var duplicatePos))
                            {
                                Cache.TryAdd(instr.Key, duplicatePos);
                            }
                        }
                    }

                    break;
                }
            }

            idx++;
            if (idx >= list.Count)
            {
                idx = 0;
            }

            //if (Cache.ContainsKey("X"))
            //{
            //    return;
            //}
        }
    }

    private static readonly Dictionary<string, (int x, int y)> Cache = new();

    private static (int x, int y) CoordinatesOf_alt(string location,
        Dictionary<string, Instruction> locationInstructions)
    {
        if (Cache.TryGetValue(location, out var cachedPosition))
        {
            return cachedPosition;
        }

        if (locationInstructions.TryGetValue(location, out var startingInstruction))
        {
            switch (startingInstruction)
            {
                case Instruction.Exactly(var x, var y):
                    Cache.Add(location, (x, y));
                    return (x, y);
                case Instruction.RelativeFrom(var locationFrom, var xDelta, var yDelta):
                {
                    var origin = CoordinatesOf_alt(locationFrom, locationInstructions);
                    var pos = (origin.x + xDelta, origin.y + yDelta);
                    Cache.Add(location, pos);
                    return pos;
                }
                case Instruction.Between(var locationA, var locationB):
                {
                    var posA = CoordinatesOf_alt(locationA, locationInstructions);
                    var posB = CoordinatesOf_alt(locationB, locationInstructions);
                    var middleX = (posB.x + posA.x) / 2;
                    var middleY = (posB.y + posA.y) / 2;
                    var pos = (middleX, middleY);
                    Cache.Add(location, pos);
                    return pos;
                }
            }
        }
        else
        {
            var from = locationInstructions.FirstOrDefault(x =>
                x.Value is Instruction.RelativeFrom from &&
                from.Location == location);

            if (from.Key != null)
            {
                var (fromLoc, instr) = from;

                var fromLocPosition = CoordinatesOf_alt(fromLoc, locationInstructions);
                var pos = (fromLocPosition.x - (instr as Instruction.RelativeFrom)!.XDelta,
                    fromLocPosition.y - (instr as Instruction.RelativeFrom)!.YDelta);
                Cache.Add(location, pos);
                return pos;
            }

            var between = locationInstructions.FirstOrDefault(x =>
                x.Value is Instruction.Between between1 &&
                (between1.LocationA == location || between1.LocationB == location));

            if (between.Key != null)
            {
                var (betweenLoc, instr) = between;

                var middlePos = CoordinatesOf_alt(betweenLoc, locationInstructions);

                var other = (instr as Instruction.Between)!.LocationA == location
                    ? (instr as Instruction.Between)!.LocationB
                    : (instr as Instruction.Between)!.LocationA;

                var otherPos = CoordinatesOf_alt(other, locationInstructions);

                var x = middlePos.x > otherPos.x
                    ? middlePos.x + (middlePos.x - otherPos.x)
                    : middlePos.x - (otherPos.x - middlePos.x);

                var y = middlePos.y > otherPos.y
                    ? middlePos.y + (middlePos.y - otherPos.y)
                    : middlePos.y - (otherPos.y - middlePos.y);

                var pos = (x, y);
                Cache.Add(location, pos);
                return pos;
            }
        }

        throw new ArgumentException();
    }

    private static (int x, int y) CoordinatesOf_alt_2(string location,
        List<KeyValuePair<string, Instruction>> locationInstructions)
    {
        if (Cache.TryGetValue(location, out var cachedPosition))
        {
            return cachedPosition;
        }

        if (locationInstructions.Any(x => x.Key == location))
        {
            var startingInstruction = locationInstructions.First(x => x.Key == location).Value;
            switch (startingInstruction)
            {
                case Instruction.Exactly(var x, var y):
                    Cache.Add(location, (x, y));
                    return (x, y);
                case Instruction.RelativeFrom(var locationFrom, var xDelta, var yDelta):
                {
                    var origin = CoordinatesOf_alt_2(locationFrom, locationInstructions);
                    var pos = (origin.x + xDelta, origin.y + yDelta);
                    Cache.Add(location, pos);
                    return pos;
                }
                case Instruction.Between(var locationA, var locationB):
                {
                    var posA = CoordinatesOf_alt_2(locationA, locationInstructions);
                    var posB = CoordinatesOf_alt_2(locationB, locationInstructions);
                    var middleX = (posB.x + posA.x) / 2;
                    var middleY = (posB.y + posA.y) / 2;
                    var pos = (middleX, middleY);
                    Cache.Add(location, pos);
                    return pos;
                }
            }
        }
        else
        {
            var from = locationInstructions.FirstOrDefault(x =>
                x.Value is Instruction.RelativeFrom from &&
                from.Location == location);

            if (from.Key != null)
            {
                var (fromLoc, instr) = from;

                var fromLocPosition = CoordinatesOf_alt_2(fromLoc, locationInstructions);
                var pos = (fromLocPosition.x - (instr as Instruction.RelativeFrom)!.XDelta,
                    fromLocPosition.y - (instr as Instruction.RelativeFrom)!.YDelta);
                Cache.Add(location, pos);
                return pos;
            }

            var between = locationInstructions.FirstOrDefault(x =>
                x.Value is Instruction.Between between1 &&
                (between1.LocationA == location || between1.LocationB == location));

            if (between.Key != null)
            {
                var (betweenLoc, instr) = between;

                var middlePos = CoordinatesOf_alt_2(betweenLoc, locationInstructions);

                var other = (instr as Instruction.Between)!.LocationA == location
                    ? (instr as Instruction.Between)!.LocationB
                    : (instr as Instruction.Between)!.LocationA;

                var otherPos = CoordinatesOf_alt_2(other, locationInstructions);

                var x = middlePos.x > otherPos.x
                    ? middlePos.x + (middlePos.x - otherPos.x)
                    : middlePos.x - (otherPos.x - middlePos.x);

                var y = middlePos.y > otherPos.y
                    ? middlePos.y + (middlePos.y - otherPos.y)
                    : middlePos.y - (otherPos.y - middlePos.y);

                var pos = (x, y);
                Cache.Add(location, pos);
                return pos;
            }
        }

        throw new ArgumentException();
    }
}
