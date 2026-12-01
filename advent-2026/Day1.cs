namespace AdventOfCode;

public class Day1 : Day, IDay
{
    public string SolveA()
    {
        var inputLines = InputLines(1);
        var Ids = inputLines.Select(i => int.Parse(i));

        var distinctIds = Ids.Distinct();
        var counts = new Dictionary<int, int>();

        foreach (var id in distinctIds){
            counts.Add(id, Ids.Count(i => i == id));
        }

        var orderedCounts = counts.OrderByDescending(i => i.Value).Select(i => i.Key);
        return orderedCounts.Take(3).Aggregate(1, (x,y) => x * y).ToString();
    }

    public string SolveB()
    {
        var inputLines = InputLines(1);
        var Ids = inputLines.Select(i => int.Parse(i));

        var distinctIds = Ids.Distinct();
        var counts = new Dictionary<int, int>();

        foreach (var id in distinctIds){
            counts.Add(id, Ids.Count(i => i == id));
        }

        var orderedCounts = counts.OrderBy(i => i.Value).Select(i => i.Key);
        return orderedCounts.Take(3).Aggregate(1, (x,y) => x * y).ToString();
    }
}