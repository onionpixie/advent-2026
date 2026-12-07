namespace AdventOfCode;

public class Day7 : Day, IDay
{
    public string SolveA()
    {
        var input = InputLines(7, true);

        var coordinates = new Dictionary<string, Coordinate>();
        var partialCoordinates = new Dictionary<string, PartialCoordinate>();
        var shovel = string.Empty;
        foreach (var line in input)
        {
            if (line.Contains(" at ", StringComparison.CurrentCulture))
            {
                var location = line.Split(' ').First();
                var coords = line.Split(' ').Last();
                coordinates.Add(location, new Coordinate(int.Parse(coords.Split(',').First()), int.Parse(coords.Split(',').Last())));
                continue;
            }

            if (line.Contains("SHOVEL"))
            {
                shovel = line;
                continue;
            }

            if (line.Contains(" between "))
            {
                var betweenLocation = line.Split(' ').First();
                var betweenLocations = line.Split(" between ").Last();
                partialCoordinates.Add(betweenLocation, new PartialCoordinate(betweenLocations.Split(" and ").First(), betweenLocations.Split(" and ").Last().Split(' ').First(), ""));
            }

            var partialLocation = line.Split(' ').First();
            var partialCoords = line.Split(" is ").Last();
            var from = line.Split(" from ").Last();
            partialCoordinates.Add(partialLocation, new PartialCoordinate(partialCoords.Split(',').First(), partialCoords.Split(',').Last().Split(' ').First(), from));
        }

        // now backsolve.
        var SHOVELFIRST = shovel.Split(" between " ).Last().Split(" and ").First();
        coordinates.TryGetValue(SHOVELFIRST, out var shovelFirstCoordinate);

        if (shovelFirstCoordinate == null)
        {
            var nextPartialCoordinate = partialCoordinates[SHOVELFIRST];
            var stack = new Stack<PartialCoordinate>();
            stack.Push(nextPartialCoordinate);
            var instructions = FindInstructions(SHOVELFIRST, stack, coordinates, partialCoordinates);

            shovelFirstCoordinate = GetCoordinate(instructions);
        }

        var SHOVELLAST = shovel.Split(" between " ).Last().Split(" and ").Last();
        coordinates.TryGetValue(SHOVELLAST, out var shovelLastCoordinate);

        while (shovelLastCoordinate == null)
        {
            var nextPartialCoordinate = partialCoordinates[SHOVELLAST];
            var stack = new Stack<PartialCoordinate>();
            stack.Push(nextPartialCoordinate);
            var instructions = FindInstructions(SHOVELLAST, stack, coordinates, partialCoordinates);

            shovelLastCoordinate = GetCoordinate(instructions);
        }

        var shovelX = shovelFirstCoordinate.X > shovelLastCoordinate.X ? shovelFirstCoordinate.X - ((shovelFirstCoordinate.X - shovelLastCoordinate.X)/2) : shovelFirstCoordinate.X - ((shovelFirstCoordinate.X - shovelLastCoordinate.X)/2);
        var shovelY = shovelFirstCoordinate.Y > shovelLastCoordinate.Y ? shovelFirstCoordinate.Y - ((shovelFirstCoordinate.Y - shovelLastCoordinate.Y)/2) : shovelFirstCoordinate.Y - ((shovelFirstCoordinate.Y - shovelLastCoordinate.Y)/2);


        return $"{shovelX},{shovelY}";
    }

    public Coordinate GetCoordinate(KeyValuePair<Coordinate, Stack<PartialCoordinate>> instructions)
    {
        var currentCoordinate = instructions.Key;
            
        while (instructions.Value.TryPeek(out var _))
        {
            var partial = instructions.Value.Pop();

            var coordinate = currentCoordinate;

            if (partial.XModifier.StartsWith('+'))
            {
                coordinate.X += int.Parse(partial.XModifier.TrimStart('+'));
            }
            else
            {
                coordinate.X -= int.Parse(partial.XModifier.TrimStart('-'));
            }

            if (partial.YModifier.StartsWith('+'))
            {
                coordinate.Y += int.Parse(partial.YModifier.TrimStart('+'));
            }
            else
            {
                coordinate.Y -= int.Parse(partial.YModifier.TrimStart('-'));
            }
            
            currentCoordinate = coordinate;
        }

        return currentCoordinate;
    }

    public KeyValuePair<Coordinate, Stack<PartialCoordinate>> FindInstructions(string point, Stack<PartialCoordinate> stack, Dictionary<string, Coordinate> coordinates, Dictionary<string, PartialCoordinate> partialCoordinates)
    {
        coordinates.TryGetValue(point, out var coordinate);

        if (coordinate != null){
            return new KeyValuePair<Coordinate, Stack<PartialCoordinate>>(coordinate, stack);
        }

        var partial = partialCoordinates[point];
        if (!string.IsNullOrWhiteSpace(partial.From)){
            stack.Push(partial);
            return FindInstructions(partial.From, stack, coordinates, partialCoordinates);
        }

        var 
    }

    public class Coordinate(int x, int y)
    {
        public int X { get; set; } = x;

        public int Y { get; set; } = y;
    }

    public class PartialCoordinate(string x, string y, string from)
    {
        public string XModifier { get; set; } = x;

        public string YModifier { get; set; } = y;

        public string From { get; set; } = from;
    }


    public string SolveB()
    {
        throw new NotImplementedException();
    }
}