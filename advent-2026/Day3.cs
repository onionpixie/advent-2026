namespace AdventOfCode;

public class Day3 : Day, IDay
{
    public string SolveA()
    {
        var program = GetInputAsCharMatrix(3, false);

        var count = 0;
        for (int i = 0; i < program[0].Length; i++)
        {
            for (int j = 0; j < program[0].Length; j++)
            {
                if (program[i][j] != '#')
                    continue;

                var toCheck = Math.Min(program[0].Length - j, program[0].Length - i);
                for (int k = 1; k < toCheck; k++)
                {
                    if (program[i][j + k] != '#')
                        continue;

                    if (program[i + k][j] != '#')
                        continue;

                    if (program[i + k][j + k] != '#')
                        continue;

                    Console.WriteLine($"Tree found at {i},{j} + {k}");
                    count ++;
                }
            }
        }
        
        return count.ToString();
    }

    public string SolveB()
    {
        var program = GetInputAsCharMatrix(3, true);

        var count = 0;
        for (int i = 0; i < program[0].Length; i++)
        {
            for (int j = 0; j < program[0].Length; j++)
            {
                if (program[i][j] != '#')
                    continue;

                var toCheck = Math.Min(program[0].Length - j, program[0].Length - i);
                for (int k = 1; k < toCheck; k++)
                {
                    var isASquare = true;
                    if (program[i][j + k] != '#')
                        isASquare = false;

                    if (isASquare && program[i + k][j] != '#')
                        isASquare = false;

                    if (isASquare && program[i + k][j + k] != '#')
                        isASquare = false;

                    if (isASquare){
                        Console.WriteLine($"Square found at {i},{j} + {k}");
                        count ++;
                    }
                }

                if (j == 0)
                    continue;
                
                var maxSize = program[0].Length;
                var size = 2;
                while (size < maxSize)
                {
                    for (int n = 1; n < size; n++)
                    {
                        try{
                        var xCord = i + n;
                        var yCord = j + (size - n);
                        if (program[xCord][yCord] != '#')
                        continue;
                        
                        xCord = xCord - (size - n);
                        yCord = j + n;
                        if (program[xCord][yCord] != '#')
                            continue;


                        if (program[i - (size - n)][j + n] != '#')
                            continue;

                        count ++;
                        }
                        catch
                        {
                            
                        }
                    }

                    size ++;
                }
            }
        }
        
        return count.ToString();
    }
}