string[] lines = File.ReadAllLines("input.txt");

int CountSquares(int x, int y)
{
    int counter = 0;

    for (int i = 1; i < lines.Length; i++)
    {
        for (int j = 0; j < lines[0].Length; j++)
        {
            int x2 = x + i;
            int y2 = y + j;

            int x3 = x - j;
            int y3 = y + i;

            int x4 = x + i - j;
            int y4 = y + j + i;

            if (x2 < 0 || x2 >= lines.Length ||
                y2 < 0 || y2 >= lines[0].Length ||
                x3 < 0 || x3 >= lines.Length ||
                y3 < 0 || y3 >= lines[0].Length ||
                x4 < 0 || x4 >= lines.Length ||
                y4 < 0 || y4 >= lines[0].Length)
                continue;

            if (lines[x2][y2] == '#' &&
                lines[x3][y3] == '#' &&
                lines[x4][y4] == '#')
            {
                counter++;
            }
        }
    }

    return counter;
}

int result = 0; 
for (int i = 0; i < lines.Length; i++)
{
    for (int j = 0; j < lines[0].Length; j++)
    {
        if (lines[i][j] == '#')
        {
            result += CountSquares(i, j);
        }
    }
}

Console.WriteLine(result);