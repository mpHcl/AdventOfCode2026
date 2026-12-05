
using System.Text.RegularExpressions;

string input = File.ReadAllText("input.txt");

string[] buttons = Regex.Matches(input, @"\[([^\]]+)\]")
    .Select(m => m.Groups[1].Value)
    .ToArray();

long ApplyButton(long result, string button)
{
    if (Regex.IsMatch(button, @"^\d+$"))
    {
        return result == 0
            ? long.Parse(button)
            : long.Parse($"{result}{button}");
    }

    if (button.StartsWith('*'))
    {
        return result * long.Parse(button[1..]);
    }

    if (button.StartsWith('/'))
    {
        return result / long.Parse(button[1..]);
    }

    if (button.Contains("->"))
    {
        string[] values = button.Split("->");

        return long.Parse(
            result.ToString().Replace(values[0], values[1])
        );
    }

    if (button == "oct")
    {
        return long.Parse(Convert.ToString(result, 8));
    }

    if (button == "bksp")
    {
        return result > 9 ? result / 10 : 0;
    }

    throw new Exception($"Unknown button: {button}");
}

long SafeApplyButton(long result, string button)
{
    long lastResult = result;
    long newResult = ApplyButton(result, button);
    return newResult <= 9999 ? newResult : lastResult;
}

HashSet<long> reachable = new() { 0 };
HashSet<long> current = new() { 0 };

while (current.Count > 0)
{
    HashSet<long> next = new();

    foreach (long value in current)
    {
        foreach (string button in buttons)
        {
            long result = SafeApplyButton(value, button);

            if (reachable.Add(result))
                next.Add(result);
        }
    }

    current = next;
}

Console.WriteLine(reachable.Sum());
