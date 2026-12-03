string[] lines = File.ReadAllLines("input.txt");

int CountSquares(int x, int y)
{
    int counter = 0;

    for (int i = 1; i < lines.Length - x; i++)
    {
        if (y + i >= lines.Length)
        {
            break;
        }

        if (lines[x][y + i] == '#' && lines[x + i][y] == '#' && lines[x + i][y + i] == '#')
        {
            counter++;
        }
    }

    return counter; 
}

int result = 0; 
for (int i = 0; i < lines.Length; i++)
{
    for (int j = 0; j < lines[0].Length; j++)
    {
        if (lines[i][j] == '#') // start
        {
            result += CountSquares(i, j);
        }
    }
}

Console.WriteLine(result);