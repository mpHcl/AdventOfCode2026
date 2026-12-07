using System.Text.RegularExpressions;

string[] instructions = File.ReadAllLines("input.txt");

Dictionary<string, (int, int)> map = new();


// Fixed coordinates
string pattern =  @"^(\w+) is at (\d+),(\d+)$";
Queue<string> remainingLines = new();

foreach (string line in instructions)
{
    Match match = Regex.Match(line, pattern);

    if (match.Success)
    {
        string name = match.Groups[1].Value;
        int x = int.Parse(match.Groups[2].Value);
        int y = int.Parse(match.Groups[3].Value);

        map[name] = (x, y);
    }
    else
    {
        remainingLines.Enqueue(line);
    } 
}

pattern = @"^(\w+) is (?:([+-]\d+),([+-]\d+) from (\w+)|between (\w+) and (\w+))$";

while (remainingLines.Count > 0)
{
    int countBeforePass = remainingLines.Count;

    for (int i = 0; i < countBeforePass; i++)
    {
        string current = remainingLines.Dequeue();

        Match match = Regex.Match(current, pattern);

        if (!match.Success)
            continue;

        string name = match.Groups[1].Value;

        if (match.Groups[2].Success)
        {
            int x = int.Parse(match.Groups[2].Value);
            int y = int.Parse(match.Groups[3].Value);
            string reference = match.Groups[4].Value;

            if (!map.ContainsKey(reference))
            {
                remainingLines.Enqueue(current);
                continue;
            }

            map[name] = (
                map[reference].Item1 + x,
                map[reference].Item2 + y
            );
        }
        else
        {
            string first = match.Groups[5].Value;
            string second = match.Groups[6].Value;

            if (!map.ContainsKey(first) || !map.ContainsKey(second))
            {
                remainingLines.Enqueue(current);
                continue;
            }

            map[name] = (
                (map[first].Item1 + map[second].Item1) / 2,
                (map[first].Item2 + map[second].Item2) / 2
            );
        }
    }

    // Jeśli po całym przebiegu liczba elementów się nie zmieniła,
    // żadnej instrukcji nie udało się rozwiązać.
    if (remainingLines.Count == countBeforePass)
    {
        Console.WriteLine($"Cannot resolve {remainingLines.Count} instructions.");
        break;
    }
}

Console.WriteLine(map["SHOVEL"]);