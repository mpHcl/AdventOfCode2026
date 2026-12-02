using System.Text;

string Rearrange(string s)
{
    Dictionary<char, int> counter = new();

    foreach (char ch in s)
    {
        counter[ch] = counter.GetValueOrDefault(ch, 0) + 1;
    }

    StringBuilder sb = new();
    string distancePattern = "rvbgyo";
    foreach (char ch in distancePattern)
    {   
        if (counter.ContainsKey(ch))
            sb.Append(ch, counter[ch]);
    }
    return sb.ToString();
}

string pattern = "roygbv";
char curr = 'r';
string program = File.ReadAllText("program.txt");

program = Rearrange(program);

int distance = 0; 
foreach (char ch in program)
{
    if (ch == curr)
    {
        distance += pattern.Length;
    }
    else
    {
        distance += (pattern.IndexOf(ch) - pattern.IndexOf(curr) + pattern.Length) % pattern.Length;
        curr = ch;
    }
}

Console.WriteLine(distance);

