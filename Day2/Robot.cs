string pattern = "roygbv";
char curr = 'r';
string program = File.ReadAllText("program.txt");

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

