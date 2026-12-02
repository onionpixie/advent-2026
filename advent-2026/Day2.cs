namespace AdventOfCode;

public class Day2 : Day, IDay
{
    public string SolveA()
    {
        var program = GetInputAsCharArray(2, false);

        var distanceTravelled = 0;
        var currentPoint = 'r';
        Dictionary<char, int> lookup = new()
        {
            {'r', 1},
            {'o', 2},
            {'y', 3},
            {'g', 4},
            {'b', 5},
            {'v', 6},
        };

        foreach (var input in program)
        {
            if (input == currentPoint)
            {
                distanceTravelled += 6;
                continue;
            }

            if (lookup[input] > lookup[currentPoint])
            {
                // e.g. currently at g going to v
                // want 6 - 4
                distanceTravelled += lookup[input] - lookup[currentPoint];
            }
            else
            {
                // e.g. currently at b going to y
                // want 6 - 5 + 3
                distanceTravelled += 6 - lookup[currentPoint] + lookup[input];
            }

            currentPoint = input;
        }

        return distanceTravelled.ToString();
    }

    public string SolveB()
    {
        var program = GetInputAsCharArray(2, false);

        var distanceTravelled = 0;
        var currentPoint = 'r';
        Dictionary<char, int> lookup = new()
        {
            {'r', 1},
            {'o', 2},
            {'y', 3},
            {'g', 4},
            {'b', 5},
            {'v', 6},
        };

        var programCharsAvailable = program.GroupBy(s => s).Select(g => new KeyValuePair<char, int> (g.Key, g.Count())).ToDictionary();
        while (programCharsAvailable.Select(c => c.Value).Sum() > 0){
            while (programCharsAvailable[currentPoint] > 0)
            {
                distanceTravelled += 6;
                programCharsAvailable[currentPoint] -= 1;
            }

            while (programCharsAvailable[currentPoint] == 0 && programCharsAvailable.Select(c => c.Value).Sum() > 0) {
                    for (int i = 1; i < 6; i++)
                    {
                        var nextWaypointDistance = lookup[currentPoint] + 6 - i;
                        if (nextWaypointDistance > 6)
                            nextWaypointDistance %= 6;

                        var nextFurthestPoint = lookup.Single(l => l.Value == nextWaypointDistance).Key;

                        if (programCharsAvailable.TryGetValue(nextFurthestPoint, out int count) && count > 0){
                            if (lookup[nextFurthestPoint] > lookup[currentPoint])
                            {
                                // e.g. currently at g going to v
                                // want 6 - 4
                                distanceTravelled += lookup[nextFurthestPoint] - lookup[currentPoint];
                            }
                            else
                            {
                                // e.g. currently at b going to y
                                // want 6 - 5 + 3
                                distanceTravelled += 6 - lookup[currentPoint] + lookup[nextFurthestPoint];
                            }

                            programCharsAvailable[nextFurthestPoint] -= 1;
                            currentPoint = nextFurthestPoint;
                            break;
                    }
                }
            }
        }

        return distanceTravelled.ToString();
    }
}